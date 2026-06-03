using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Printing;
using Microsoft.Web.WebView2.Core;
using System.Security.Policy;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.WinForms;
using System.Reflection;

namespace _2CQR
{
    public partial class FormCatalog : Form
    {
        #region Declaration 

        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private bool isWebViewInitialized = false;
        // Variables to store the last visited URLs for each section
        private string lastCatalogUrl = (DC.dAHolder[(int)DC.dAName.CatalogLink]);
        private string lastBookDetailsUrl = (DC.dAHolder[(int)DC.dAName.BookDetailsLink]);
        private string lastReportsUrl = (DC.dAHolder[(int)DC.dAName.ReportsLink]);

        bool catalogLink = (DC.dAHolder[(int)DC.dAName.CatalogLink] != "-");
        bool bookDetailsLink = (DC.dAHolder[(int)DC.dAName.BookDetailsLink] != "-");
        bool reportsLink = (DC.dAHolder[(int)DC.dAName.ReportsLink] != "-");

        #endregion

        // Field Constructor
        public FormCatalog()
        {
            // Initialize Component
            InitializeComponent();
            SetDoubleBuffered(this, true);
            DoItFirst();
        }

        private void SetDoubleBuffered(Control control, bool value)
        {
            try
            {
                control.GetType().GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(control, value, null);
            }
            catch
            {
            }

            foreach (Control child in control.Controls)
            {
                SetDoubleBuffered(child, value);
            }
        }

        // To increase the painting speed of screen on loading
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;  // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }


        // Do this functionality first        
        public void DoItFirst()
        {
            this.WindowState = FormWindowState.Maximized;

            InitializeWebView2();
            ImagesLoading();
            // Resize Controls
            foreach (Control control in this.Controls)
            {
                DC.resizeFlag = false;
                DC.SelfServiceResize(control);
            }
            UpdateNavigationButtonsBasedOnLinks();
        }


        public void ImagesLoading()
        {
            //Load Images
            try
            {
                // Load the image
                this.BackgroundImage = Image.FromFile(DC.IMAGEFOLLOC + "BG1." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.pictureBoxBackward.Image = Image.FromFile(DC.IMAGEFOLLOC + "ButBackward." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.pictureBoxForward.Image = Image.FromFile(DC.IMAGEFOLLOC + "ButForward." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.pictureBoxRefresh.Image = Image.FromFile(DC.IMAGEFOLLOC + "ButRefreshward." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
                this.pictureBoxHome.Image = Image.FromFile(DC.IMAGEFOLLOC + "ButHome." + DC.dAHolder[(int)DC.dAName.ImageFormat]);
            }
            // If image not found in required location
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "EFoM11003:" + ex.ToString());
            }
        }
        

        private async void InitializeWebView2()
        {
            try
            {
                webView = new Microsoft.Web.WebView2.WinForms.WebView2();
                webView.Dock = DockStyle.Fill;

                // Add the WebView2 control to your panel or form
                panel1.Controls.Add(webView);
                // Handle the NavigationCompleted event
                webView.NavigationCompleted += WebView_NavigationCompleted;
                // Hook the event to capture navigation completion
               // webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;

                // Handle the CoreWebView2InitializationCompleted event
                webView.CoreWebView2InitializationCompleted += WebView_CoreWebView2InitializationCompleted;

                // Handle the CoreWebView2InitializationCompleted event
                webView.CoreWebView2InitializationCompleted += WebView_CoreWebView2InitializationCompleted;
                string userDataFolder = @"C:\2CQR\ICS\VSWebView2Cache";
                webView.CreationProperties = new CoreWebView2CreationProperties()
                {
                    UserDataFolder = userDataFolder
                };
                await webView.EnsureCoreWebView2Async();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataIni0001:" + ex.ToString());
            }
        }
        private async Task ClearCacheAsync(WebView2 webView)
        {
            if (webView.CoreWebView2 != null)
            {
                string clearCacheScript = "window.location.reload(true);";
                await webView.CoreWebView2.ExecuteScriptAsync(clearCacheScript);
            }
        }
        private async void WebView_CoreWebView2InitializationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {
            try
            {
                if (e.IsSuccess)
                {
                    isWebViewInitialized = true; // Set the flag to indicate WebView2 is initialized

                    if (webView.CoreWebView2 != null)
                    {
                        // Attach event handlers and load the initial URL
                        webView.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
                        await ClearCacheAsync(webView);
                    }
                }
                else
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataIni0002:WebView2 is initialized Failed ");
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataIni0003:" + ex.ToString());
            }
        }

        private void CoreWebView2_NewWindowRequested(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NewWindowRequestedEventArgs e)
        {
            try
            {
                if (isWebViewInitialized && webView.CoreWebView2 != null)
                {
                    // Load the target URL in the same WebView2 control
                    webView.CoreWebView2.Navigate(e.Uri);
                    e.Handled = true; // Set Handled to true to indicate the new window request is handled
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataIni0004:" + ex.ToString());
            }
        }

        private void LoadUrl(string url)
        {
            try
            {
                if (isWebViewInitialized && webView.CoreWebView2 != null)
                {
                    Uri uri;
                    if (Uri.TryCreate(url, UriKind.Absolute, out uri))
                    {
                        // Navigate within the same WebView2 control
                        webView.CoreWebView2.Navigate(uri.ToString());
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00010:" + "LoadURL Failed");
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataIni0005:" + ex.ToString());
            }
        }

        private void WebView_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            try
            {
                textBoxLiveURL.Text = webView.CoreWebView2.Source;
                UpdateLastUrl();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00005:" + ex.ToString());
            }
        }
        // On closing the FormMain1
        private void FormMain1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Dispose the WebView2 control to clean up resources
            webView.Dispose();
        }

        //private void pictureBoxBackward_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (webView.CoreWebView2 != null)
        //        {
        //            // Navigate forward in the web page history
        //            if (webView.CoreWebView2.CanGoBack)
        //            {
        //                webView.GoBack();
        //            }
        //            try
        //            {
        //                // Save the last visited URL based on the current functionality
        //                string currentUrl = webView.Source.ToString();
        //                if (DC.Functionality == 8) // Catalog
        //                {
        //                    lastCatalogUrl = currentUrl;
        //                }
        //                else if (DC.Functionality == 4) // Book Details
        //                {
        //                    lastBookDetailsUrl = currentUrl;
        //                }
        //                else if (DC.Functionality == 6) // Reports
        //                {
        //                    lastReportsUrl = currentUrl;
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataNav0006: " + ex.ToString());
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00006:" + ex.ToString());
        //    }
        //}

        //private void pictureBoxForward_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (webView.CoreWebView2 != null)
        //        {
        //            // Navigate forward in the web page history
        //            if (webView.CoreWebView2.CanGoForward)
        //            {
        //                webView.GoForward();
        //            }
        //            try
        //            {
        //                // Save the last visited URL based on the current functionality
        //                string currentUrl = webView.Source.ToString();
        //                if (DC.Functionality == 8) // Catalog
        //                {
        //                    lastCatalogUrl = currentUrl;
        //                }
        //                else if (DC.Functionality == 4) // Book Details
        //                {
        //                    lastBookDetailsUrl = currentUrl;
        //                }
        //                else if (DC.Functionality == 6) // Reports
        //                {
        //                    lastReportsUrl = currentUrl;
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataNav0006: " + ex.ToString());
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00007:" + ex.ToString());
        //    }
        //}

        private void pictureBoxBackward_Click(object sender, EventArgs e)
        {
            try
            {
                if (webView.CoreWebView2 != null && webView.CoreWebView2.CanGoBack)
                {
                    webView.GoBack();
                    UpdateLastUrl(); // Update the last visited URL after navigating backward
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00006: " + ex.ToString());
            }
        }

        private void pictureBoxForward_Click(object sender, EventArgs e)
        {
            try
            {
                if (webView.CoreWebView2 != null && webView.CoreWebView2.CanGoForward)
                {
                    webView.GoForward();
                    UpdateLastUrl(); // Update the last visited URL after navigating forward
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00007: " + ex.ToString());
            }
        }

        // This method will update the last URL based on the current functionality
        private void UpdateLastUrl()
        {
            try
            {
                string currentUrl = webView.Source.ToString(); // Get the current URL after navigation

                if (!string.IsNullOrEmpty(currentUrl))
                {
                    if (DC.Functionality == 8) // Catalog
                    {
                        lastCatalogUrl = currentUrl;
                    }
                    else if (DC.Functionality == 4) // Book Details
                    {
                        lastBookDetailsUrl = currentUrl;
                    }
                    else if (DC.Functionality == 6) // Reports
                    {
                        lastReportsUrl = currentUrl;
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataNav0006: " + ex.ToString());
            }
        }
        private void pictureBoxRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // Reload the current web page
                webView.Reload();
                UpdateLastUrl();
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00008:" + ex.ToString());
            }
        }


        //public void pictureBoxHome_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        bool catalogLink = (DC.dAHolder[(int)DC.dAName.CatalogLink] != "-");
        //        bool bookDetailsLink = (DC.dAHolder[(int)DC.dAName.BookDetailsLink] != "-");
        //        bool ReportsLink = (DC.dAHolder[(int)DC.dAName.ReportsLink] != "-");

        //        if (catalogLink && DC.Functionality == 8)//&& DC.notify == "FormMainCatalog"
        //        {
        //            textBoxLiveURL.Text = DC.dAHolder[(int)DC.dAName.CatalogLink];
        //        }
        //        else if (bookDetailsLink && DC.Functionality==4)
        //        {
        //            textBoxLiveURL.Text = DC.dAHolder[(int)DC.dAName.BookDetailsLink];
        //        }
        //        else if (ReportsLink && DC.Functionality==6)
        //        {
        //            textBoxLiveURL.Text = DC.dAHolder[(int)DC.dAName.ReportsLink];
        //        }

        //        LoadUrl(textBoxLiveURL.Text);
        //    }
        //    catch (Exception ex)
        //    {
        //        DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00009:" + ex.ToString());
        //    }
        //}

        // Method to set content and load URL based on the view type

        public void pictureBoxHome_Click(object sender, EventArgs e)
        {
            try
            {

                // Check the functionality and set the last visited URL for each view
                if (catalogLink && DC.Functionality == 8)
                {
                    lastCatalogUrl = DC.dAHolder[(int)DC.dAName.CatalogLink];
                    // Load the last URL for Catalog or set the new one
                    LoadUrlIfChanged(ref lastCatalogUrl, DC.dAHolder[(int)DC.dAName.CatalogLink]);
                }
                else if (bookDetailsLink && DC.Functionality == 4)
                {
                    lastBookDetailsUrl = DC.dAHolder[(int)DC.dAName.BookDetailsLink];
                    // Load the last URL for Book Details or set the new one
                    LoadUrlIfChanged(ref lastBookDetailsUrl, DC.dAHolder[(int)DC.dAName.BookDetailsLink]);
                }
                else if (reportsLink && DC.Functionality == 6)
                {
                    lastReportsUrl = DC.dAHolder[(int)DC.dAName.ReportsLink];
                    // Load the last URL for Reports or set the new one
                    LoadUrlIfChanged(ref lastReportsUrl, DC.dAHolder[(int)DC.dAName.ReportsLink]);
                }

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00009: " + ex.ToString());
            }
        }
        public void Action_Click(object sender, EventArgs e)
        {
            try
            {

                // Check the functionality and set the last visited URL for each view
                if (catalogLink && DC.Functionality == 8)
                {
                    // Load the last URL for Catalog or set the new one
                    LoadUrlIfChanged(ref lastCatalogUrl, DC.dAHolder[(int)DC.dAName.CatalogLink]);
                }
                else if (bookDetailsLink && DC.Functionality == 4)
                {
                    // Load the last URL for Book Details or set the new one
                    LoadUrlIfChanged(ref lastBookDetailsUrl, DC.dAHolder[(int)DC.dAName.BookDetailsLink]);
                }
                else if (reportsLink && DC.Functionality == 6)
                {
                    // Load the last URL for Reports or set the new one
                    LoadUrlIfChanged(ref lastReportsUrl, DC.dAHolder[(int)DC.dAName.ReportsLink]);
                }

            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCata00009: " + ex.ToString());
            }
        }
        // Load the last URL or navigate if it's new
        private void LoadUrlIfChanged(ref string lastUrl, string newUrl)
        {
            try
            {
                if (isWebViewInitialized && webView.CoreWebView2 != null)
                {
                    // If there's a saved last URL, load it, otherwise navigate to the new URL
                    if (string.IsNullOrEmpty(lastUrl) || lastUrl != newUrl)
                    {
                        if (lastUrl == "about:blank")
                        {
                            // Navigate to the new visited URL
                            webView.CoreWebView2.Navigate(newUrl);
                        }
                        else if(lastUrl != newUrl)
                        {
                            // Navigate to the last visited URL
                            webView.CoreWebView2.Navigate(lastUrl);
                        }
                        else
                        {
                            // Navigate to the last visited URL
                            webView.CoreWebView2.Navigate(lastUrl);
                        }
                    }
                    else
                    {
                        // Navigate to the last visited URL
                        webView.CoreWebView2.Navigate(newUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrFormCataIni0005: " + ex.ToString());
            }
        }

        private void UpdateNavigationButtonsBasedOnLinks()
        {
            try
            {
                // Check if any one link is being used at a time
                if ((catalogLink && !bookDetailsLink && !reportsLink) ||
                    (!catalogLink && bookDetailsLink && !reportsLink) ||
                    (!catalogLink && !bookDetailsLink && reportsLink))
                {
                    pictureBoxBackward.Enabled = true;
                    pictureBoxForward.Enabled = true;
                    pictureBoxBackward.Visible = true;
                    pictureBoxForward.Visible = true;
                }
                else
                {
                    // Disable the buttons if none or more than one link is in use
                    pictureBoxBackward.Enabled = false;
                    pictureBoxForward.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                // Log the exception in the error log
                DC.ErrorLogFile(DC.ERRFILELOC, "ErrUpdateNavButtons: " + ex.ToString());
            }
        }


    }
}
