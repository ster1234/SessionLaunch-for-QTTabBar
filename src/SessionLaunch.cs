using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Windows.Forms;
[assembly:System.Reflection.AssemblyTitle("SessionLaunch for QTTabBar")]
[assembly:System.Reflection.AssemblyDescription("SessionLaunch for QTTabBar")]
[StructLayout(LayoutKind.Sequential)]
struct PointXY {public int x,y;}
[ComImport,Guid("ff9ce68e-060d-4120-81f9-f3061c703225"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IExplorerHost {
 [PreserveSig] int ShowWindow(IntPtr pidl, uint flags, PointXY point,int show,IntPtr owner,IntPtr context,IntPtr handshake);
}
class QTDirect {
 [DllImport("shell32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)] static extern IntPtr ILCreateFromPathW(string path);

 [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
 static extern bool SHGetPathFromIDListW(byte[] pidl,System.Text.StringBuilder path);
 static byte[] Folder(object value){
  byte[] b=value as byte[];
  if(b==null||b.Length<24||b.Length>65535)return null;
  int i=0;
  while(i<=b.Length-2){
   int n=BitConverter.ToUInt16(b,i);
   if(n==0)break;
   if(n<3)return null;
   i+=n;
  }
  if(i!=b.Length-2)return null;
  var sb=new System.Text.StringBuilder(260);
  if(!SHGetPathFromIDListW(b,sb))return null;
  string path=sb.ToString();
  if(path.Length<3||path[1]!=':'||path[2]!='\\'||!char.IsLetter(path[0]))return null;
  try {
   var drive=new DriveInfo(path.Substring(0,3));
   if(drive.DriveType==DriveType.CDRom){
    if(!drive.IsReady)return null;
   }else if(drive.DriveType!=DriveType.Fixed)return null;
  }catch(IOException){return null;}catch(UnauthorizedAccessException){return null;}
  return Directory.Exists(path)?b:null;
 }
 [STAThread] static int Main(){
  IntPtr id=IntPtr.Zero;object host=null;
  try{
   using(var hash=System.Security.Cryptography.SHA256.Create())
   using(var f=File.OpenRead(Path.Combine(Environment.SystemDirectory,"ExplorerFrame.dll")))
    if(!Environment.Is64BitProcess||BitConverter.ToString(hash.ComputeHash(f)).Replace("-","")!="8DF139C05C2BA17EC093C2D66F60FD736599A61D05A19261E8E471F3F66FF40E")throw new NotSupportedException("ExplorerFrame.dll のバージョンが変わりました。互換性を再確認してください。");
   byte[] first=null,selected=null;int index=0;
   using(var k=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Quizo\QTTabBar\Volatile\Restoration")){
    if(k!=null){
     first=Folder(k.GetValue("0"));
     if(int.TryParse(Convert.ToString(k.GetValue("")),out index)&&index>0)selected=Folder(k.GetValue(index.ToString()));
    }
   }
   // A path can identify more than one shell route. Keep the validated PIDL
   // from the saved tab (including Desktop children and known folders).
   // The shell receives an independent buffer valid through ShowWindow.
   byte[] target=selected??first;
   if(target!=null){
    id=Marshal.AllocCoTaskMem(target.Length);
    Marshal.Copy(target,0,id,target.Length);
   }else{
    id=ILCreateFromPathW(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
   }
   if(id==IntPtr.Zero)throw new DirectoryNotFoundException();
   host=Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("5BD95610-9434-43C2-886C-57852CC8A120")));
   int hr=((IExplorerHost)host).ShowWindow(id,0,new PointXY(),1,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
   Marshal.ThrowExceptionForHR(hr);
   return 0;
  }catch(Exception e){MessageBox.Show(e.Message,"SessionLaunch for QTTabBar");return 1;}
  finally{if(id!=IntPtr.Zero)Marshal.FreeCoTaskMem(id);if(host!=null)Marshal.ReleaseComObject(host);}
 }
}
