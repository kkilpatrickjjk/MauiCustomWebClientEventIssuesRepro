using Android.Graphics;
using Android.Net.Http;
using Android.Runtime;
using Android.Webkit;
using Microsoft.Maui.Handlers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1
{
    partial class MyCustomWebViewHandler : WebViewHandler
    {
        protected override Android.Webkit.WebView CreatePlatformView()
        {
            var platformView = base.CreatePlatformView();

            platformView.SetWebViewClient(new CustomWebViewClient());
            
            return platformView;
        }
    }

    public class CustomWebViewClient : global::Android.Webkit.WebViewClient
    {
        public CustomWebViewClient()
        {
        }

        public override void OnReceivedError(global::Android.Webkit.WebView? view, IWebResourceRequest? request, WebResourceError? error)
        {
            Debug.WriteLine("In on received error");
        }

        public override void OnReceivedError(global::Android.Webkit.WebView? view, [GeneratedEnum] ClientError errorCode, string? description, string? failingUrl)
        {
            Debug.WriteLine("In on received error");
        }

        public override void OnLoadResource(global::Android.Webkit.WebView? view, string? url)
        {
            Debug.WriteLine("In on load resource");
            base.OnLoadResource(view, url);
        }
        
        public override void OnPageFinished(global::Android.Webkit.WebView? view, string? url)
        {
            Debug.WriteLine("In on page finished");
            base.OnPageFinished(view, url);
        }

        public override void OnPageStarted(global::Android.Webkit.WebView? view, string? url, Bitmap? favicon)
        {
            Debug.WriteLine("In on page started");
            base.OnPageStarted(view, url, favicon);
        }

        public override WebResourceResponse ShouldInterceptRequest(Android.Webkit.WebView? view, IWebResourceRequest? request)
        {
            Debug.WriteLine("In should intercept request");
            Debugger.Break();
            Debug.WriteLine(request!.Url!.ToString());

            return base.ShouldInterceptRequest(view, request)!;
        }
    }
}
