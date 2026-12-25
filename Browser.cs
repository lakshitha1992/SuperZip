using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.Windows.Storage.Pickers;
using Windows.System;
namespace SuperZip;

public record BrowserRow(string Name,string Full,bool Folder,string Size,bool InArchive=false)
{
    public string Glyph => Folder ? "\uE8B7" : MainWindow.IsArchive(Name) ? "\uF012" : "\uE8A5";
    public string Kind => Folder ? "Folder" : MainWindow.IsArchive(Name) ? "Archive" :
        Path.GetExtension(Name).TrimStart('.').ToUpperInvariant()+" file";
    public static string Bytes(long n) {
        string[] units={"B","KB","MB","GB","TB"};
        int i=0; double size=n;
        while(size>=1024 && i<4){size/=1024;i++;}
        return $"{size:0.##} {units[i]}";
    }
}

public sealed partial class MainWindow
{
    record Location(string Path,string Sub="");
    Location here=new(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
    readonly Stack<Location> history=new();
    List<BrowserRow> rows=new();
    List<Entry> entries=new();
    internal static bool IsArchive(string path)=>Archives.Contains(Path.GetExtension(path),StringComparer.OrdinalIgnoreCase);

    void Place(StackPanel panel,string name,string path,string glyph){
        if(string.IsNullOrEmpty(path))return;
        var line=new StackPanel{Orientation=Orientation.Horizontal,Spacing=10};
        line.Children.Add(new FontIcon{Glyph=glyph,FontSize=16});
        line.Children.Add(new TextBlock{Text=name});
        var button=new Button{Content=line,HorizontalAlignment=HorizontalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Left};
        button.Click+=async (_,_)=>await Open(path);
        panel.Children.Add(button);
    }
    void AddDrive(string path)
    {
        var title = new TextBlock { Text = path };
        var heading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        heading.Children.Add(new FontIcon { Glyph = "\uEDA2", FontSize = 16 });
        heading.Children.Add(title);
        var bar = new ProgressBar { Maximum = 100, Height = 6, Visibility = Visibility.Collapsed };
        var details = new TextBlock { FontSize = 12, Opacity = 0.8, TextWrapping = TextWrapping.Wrap };
        var content = new StackPanel { Spacing = 6, Children = { heading, bar, details } };
        var button = new Button
        {
            Content = content,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch
        };
        button.Click += async (_, _) => await Open(path);
        Drives.Children.Add(button);

        bool reading = false;
        async void RefreshDrive()
        {
            if (reading) return;
            reading = true;
            try
            {
                var (total, free) = await Task.Run(() =>
                {
                    var drive = new DriveInfo(path);
                    return drive.IsReady ? (drive.TotalSize, drive.TotalFreeSpace) : (0L, 0L);
                });
                if (total <= 0) throw new IOException();
                var used = total - free;
                bar.Value = 100.0 * used / total;
                bar.Visibility = Visibility.Visible;
                title.Text = $"{path}   {bar.Value:0}% used";
                details.Text = $"{BrowserRow.Bytes(used)} used · {BrowserRow.Bytes(free)} free";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                title.Text = path;
                bar.Visibility = Visibility.Collapsed;
                details.Text = "Space unavailable";
            }
            finally { reading = false; }
        }
        button.Loaded += (_, _) => RefreshDrive();
        Activated += (_, args) =>
        {
            if (args.WindowActivationState != WindowActivationState.Deactivated) RefreshDrive();
        };
        DriveSpaceChanged += RefreshDrive;
    }

    event Action? DriveSpaceChanged;

    void Setup(){
        Place(Places,"Home",here.Path,"\uE80F");
        Place(Places,"Desktop",Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"\uE7F4");
        Place(Places,"Downloads",Path.Combine(here.Path,"Downloads"),"\uE896");
        Place(Places,"Documents",Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"\uE8A5");
        Place(Places,"Pictures",Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),"\uEB9F");
        foreach(var d in Directory.GetLogicalDrives()) AddDrive(d);
        Root.Loaded+=Start;
    }
    async void Start(object sender,RoutedEventArgs e){
        Root.Loaded-=Start;
        var args=Environment.GetCommandLineArgs();
        try{
            if(args.Length>=2 && args[1].StartsWith("--shell-") &&
               int.TryParse(args[1][8..],out var mode) && mode is >=1 and <=4){
                var paths=await new ExplorerSelection().Receive(mode);
                var parent=Path.GetDirectoryName(paths[0])!;
                await Open(parent);
                if(mode==1) await Compress(paths, shell:true);
                else if(mode==2) await Compress(paths,Unique(paths.Count==1 ? paths[0] : Path.Combine(parent,"Archive"),".zip"), shell:true);
                else if(mode==3) await Compress(paths, individual:true, shell:true);
                else foreach(var path in paths){
                    if(!File.Exists(path)||!IsArchive(path))continue;
                    await Open(path);
                    if(_archive!=path || Status.IsOpen)return;
                    await Extract(Path.GetDirectoryName(path)!,false);
                    if(Status.Severity!=InfoBarSeverity.Success)return;
                }
            } else if(args.Length==3 && args[1]=="--zip"){
                var source=Path.GetFullPath(args[2]).TrimEnd('\\');
                if(!Directory.Exists(source)&&!File.Exists(source))throw new IOException("Source unavailable.");
                await Open(Path.GetDirectoryName(source)!);
                await Compress(new(){source},Unique(source,".zip"), shell:true);
            } else if(args.Length==3 && args[1]=="--extract"){
                await Open(args[2]);
                if(_archive!=null && !Status.IsOpen)await Extract(Path.GetDirectoryName(_archive)!,false);
            } else await Open(args.Length==2 ? args[1] : here.Path);
        }catch(Exception ex){Show(ex.Message,InfoBarSeverity.Error);}
        if (args.Length == 1) await CheckUpdates(false);
    }
    static string Unique(string stem,string ext){
        string path=stem+ext;
        for(int i=2;Path.Exists(path);i++)path=stem+" ("+i+")"+ext;
        return path;
    }
    static List<BrowserRow> Disk(string path,CancellationToken token){
        var result=new List<BrowserRow>();
        foreach(var file in new DirectoryInfo(path).EnumerateFileSystemInfos()){
            token.ThrowIfCancellationRequested();
            try{
                if((file.Attributes&(FileAttributes.Hidden|FileAttributes.System))!=0)continue;
                result.Add(new(file.Name,file.FullName,file is DirectoryInfo,file is FileInfo f?BrowserRow.Bytes(f.Length):""));
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        return result;
    }
    static List<BrowserRow> Inside(List<Entry> contents,string prefix){
        var result=new Dictionary<string,BrowserRow>(StringComparer.Ordinal);
        foreach(var item in contents){
            string path=item.Name.Replace('/','\\').TrimEnd('\\');
            if(!path.StartsWith(prefix,StringComparison.Ordinal))continue;
            var rest=path[prefix.Length..];
            var name=rest.Split('\\')[0];
            if(name is "" or "." or "..")continue;
            bool folder=rest.Length>name.Length || item.Folder;
            result.TryAdd(name,new(name,prefix+name,folder,folder?"":item.Size,true));
        }
        return result.Values.ToList();
    }
    Task Open(string path)=>Visit(new(path),true,true);
    async Task Visit(Location destination,bool push=true,bool reload=false){
        await Work("",async (_,token)=>{
            var path=Path.GetFullPath(destination.Path);
            destination=destination with {Path=path};
            bool disk=Directory.Exists(path);
            var content=entries;
            if(!disk && (reload || _archive!=path)){
                if(!File.Exists(path))throw new IOException("Location unavailable.");
                content=await ArchiveEngine.List(path,Password.Password,token);
            }
            var next=await Task.Run(()=>{
                var items=disk?Disk(path,token):Inside(content,destination.Sub);
                return items.OrderByDescending(x=>x.Folder).ThenBy(x=>x.Name,StringComparer.CurrentCultureIgnoreCase).ToList();
            },token);
            if(push && here!=destination)history.Push(here);
            here=destination;
            _archive=disk?null:path;
            entries=disk?new():content;
            rows=next;
            Address.Text=path+(disk?"":"\\"+here.Sub);
            Filter.Text="";
            Render();
        });
    }
    void Render(){
        var shown=rows.Where(r=>r.Name.Contains(Filter.Text,StringComparison.CurrentCultureIgnoreCase)).ToList();
        Items.ItemsSource=shown;
        Hint.Text=Filter.Text.Length>0?"No matching items":"This folder is empty";
        Hint.Visibility=shown.Count==0?Visibility.Visible:Visibility.Collapsed;
        UpdateActions();
    }
    void UpdateActions(){
        int n=Items.SelectedItems.Count;
        Individual.IsEnabled=Pack.IsEnabled=_archive==null && n>0;
        Unpack.IsEnabled=_archive!=null && n>0;
        Verify.IsEnabled=ExtractButton.IsEnabled=_archive!=null;
        ClearItems.IsEnabled=n>0;
        Back.IsEnabled=history.Count>0;
        Up.IsEnabled=Path.GetDirectoryName(here.Path)!=null;
        Summary.Text=(_archive==null?"Computer":"Archive")+"    ·    "+Items.Items.Count+" items    ·    "+n+" selected"+(_archive == null ? "" : "   ·   Drag entries to a folder to extract");
    }
    void Selection(object s,SelectionChangedEventArgs e)=>UpdateActions();
    void Search(object s,TextChangedEventArgs e){if(Items!=null)Render();}
    async void GoBack(object s,RoutedEventArgs e){
        if(history.TryPeek(out var last)){await Visit(last,false);if(here==last)history.Pop();UpdateActions();}
    }
    async void GoUp(object s,RoutedEventArgs e){
        if(here.Sub.Length>0){
            string parent=Path.GetDirectoryName(here.Sub.TrimEnd('\\'))??"";
            await Visit(here with {Sub=parent.Length==0?"":parent+"\\"});
        }else if(Path.GetDirectoryName(here.Path) is string dir)await Open(dir);
    }
    async void NavigatePath(object s,KeyRoutedEventArgs e){if(e.Key==VirtualKey.Enter)await Open(Address.Text.Trim().Trim('"'));}
    async void Refresh(object s,RoutedEventArgs e)=>await Visit(here,false,true);
    async void Defaults(object s,RoutedEventArgs e)=>await Launcher.LaunchUriAsync(new Uri("ms-settings:defaultapps"));
    async void EnterRow(object s,DoubleTappedRoutedEventArgs e){
        if((e.OriginalSource as FrameworkElement)?.DataContext is BrowserRow row)await Enter(row);
    }
    async void RowKey(object s,KeyRoutedEventArgs e){
        if(e.Key==VirtualKey.Enter && Items.SelectedItem is BrowserRow row){e.Handled=true;await Enter(row);}
        else if(e.Key==VirtualKey.Back)GoUp(s,e);
    }
    async Task Enter(BrowserRow row){
        if(_archive==null){
            if(row.Folder||IsArchive(row.Full))await Open(row.Full);
            else Show("Select files and choose Compress to create an archive.",InfoBarSeverity.Informational);
        }else if(row.Folder)await Visit(here with {Sub=row.Full+"\\"});
        else await ChooseDestination(true);
    }
    async void PackSelection(object s,RoutedEventArgs e)=>await Compress(Items.SelectedItems.Cast<BrowserRow>().Select(r=>r.Full).ToList());
    async void UnpackSelection(object s,RoutedEventArgs e)=>await ChooseDestination(true);
    async void OnExtract(object s,RoutedEventArgs e)=>await ChooseDestination(false);
    async Task ChooseDestination(bool selected){
        var folder=await new FolderPicker(AppWindow.Id).PickSingleFolderAsync();
        if(folder!=null)await Extract(folder.Path,selected);
    }
    async Task Extract(string parent,bool selected){
        if(_archive==null)return;
        string output=Unique(Path.Combine(parent,Path.GetFileNameWithoutExtension(_archive)+"_extracted"),"");
        var names = selected ? Items.SelectedItems.Cast<BrowserRow>().Select(r => r.Full).ToArray() : Array.Empty<string>();
        if (selected && names.Length == 0) return;
        bool success=false;
        await Work("Extracted to "+output,async (progress,token)=>{
            await ArchiveEngine.Extract(_archive,output,names,Password.Password,progress,token);
            success=true;
        });
        if(success && Directory.Exists(output)){
            await Open(output);
            DriveSpaceChanged?.Invoke();
            Show("Extracted to "+output,InfoBarSeverity.Success);
        }
    }
}
