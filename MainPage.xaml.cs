using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage.Streams;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace ClassBrowser
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        int count = 1;
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void addbtn_Click(object sender, RoutedEventArgs e)
        {
            count++;

            PivotItem newtab = new PivotItem();
            
            StackPanel stp = new StackPanel{Orientation = Orientation.Horizontal};
            TextBlock headertxt = new TextBlock {Text = "Tab " + count};
            headertxt.Margin = new Thickness(0,0,10,0);
            Button closebtn = new Button { Content = "✕" };

            closebtn.Tapped += (s, b) => {
                b.Handled = true;
                MainTab.Items.Remove(newtab);
                count--;
            };

            stp.Children.Add(headertxt);
            stp.Children.Add(closebtn);

            newtab.Header = stp;

            WebView newview = new WebView() 
            {
                Source = new Uri("https://www.bing.com")
            };
            newview.NewWindowRequested += (s, args) =>
            {
                // 1. Stop the default behavior (opening the external browser)
                args.Handled = true;

                // 2. Load the URL in the CURRENT WebView instead
                s.Navigate(args.Uri);

                // ALTERNATIVE: You could call your "addbtn_Click" logic here 
                // to open the link in a NEW TAB instead!
            };
            newtab.Content = newview;
            MainTab.Items.Add(newtab);
            MainTab.SelectedItem = newtab;

            UpdatePreviews();
        }



        private async void UpdatePreviews()
        {
            Thumbnail.Children.Clear();

            foreach (PivotItem item in MainTab.Items) 
            {
                if (item.Content is WebView tabview) 
                {
                    var stream = new InMemoryRandomAccessStream();
                    await tabview.CapturePreviewToStreamAsync(stream);

                    BitmapImage image = new BitmapImage();
                    stream.Seek(0);
                    await image.SetSourceAsync(stream);

                    Image imagecontrol = new Image() 
                    {
                        Source = image,
                        Height = 200,
                        Width = 200,
                        Margin = new Thickness(5)
                    };
                    Thumbnail.Children.Add(imagecontrol);
                }
            }
        }

        private void backbtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainTab.SelectedItem is PivotItem currentTab &&
                    currentTab.Content is WebView currentWebView)
            {
                if (currentWebView.CanGoBack)
                {
                    currentWebView.GoBack();
                }
            }
        }

        private void forwardbtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainTab.SelectedItem is PivotItem currentTab &&
                    currentTab.Content is WebView currentWebView)
            {
                if (currentWebView.CanGoForward)
                {
                    currentWebView.GoForward();
                }
            }
        }

        private void closebtn1_Click(object sender, RoutedEventArgs e)
        {
            if (MainTab.SelectedItem is PivotItem currentitem) 
            {
                MainTab.Items.Remove(currentitem);
                count--;
            }
        }
    }
}
