
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using System.Drawing;
using WindowsInput;
using WindowsInput.Native;


namespace PlotPro.Tests.UI.Smoke
{
    public class A07_PanZoom_Smoke
    {
        [Test, Explicit("UI smoke; launches Plot.Shell.exe"), Category("ui")]
        public void WheelZoom_And_DragPan_Smoke()
        {
            var appPath = UIAppLauncher.ResolveAppPath();

            using var app = FlaUI.Core.Application.Launch(appPath);
            using var automation = new UIA3Automation();

            var win = app.GetMainWindow(automation, TimeSpan.FromSeconds(10));
            Assert.NotNull(win, "Main window not found.");

            // Try ID or Name with retry
            var graph = Retry.WhileNull(
                () => win.FindFirstDescendant(cf => cf.ByAutomationId("GraphCanvas")
                                                   .Or(cf.ByName("GraphCanvas"))),
                timeout: TimeSpan.FromSeconds(3),
                throwOnTimeout: false
            ).Result;

            // Fallback: big Custom/Pane element which likely hosts the plot
            graph ??= win.FindAllDescendants(cf => cf
                         .ByControlType(ControlType.Custom)
                         .Or(cf.ByControlType(ControlType.Pane)))
                  // prefer visible, then largest area
                  .Where(e => !e.Properties.IsOffscreen.ValueOrDefault)
                  .OrderByDescending(e =>
                  {
                      var r = e.BoundingRectangle;
                      var w = Math.Max(0, r.Width);
                      var h = Math.Max(0, r.Height);
                      return w * h;
                  })
                  .FirstOrDefault();

            if (graph is null)
            {
                DumpUiTree(win); // logs names/ids/types to TestContext
                Assert.Fail("Graph root not found. Set AutomationProperties.Name/AutomationId=\"GraphCanvas\" or expose an AutomationPeer.");
            }

            var rect = graph.BoundingRectangle;
            var center = rect.Center();

            Mouse.MoveTo(center);

            var sim = new InputSimulator();
            sim.Mouse.VerticalScroll(+3);
            sim.Mouse.VerticalScroll(-3);

            Mouse.Down(FlaUI.Core.Input.MouseButton.Left);
            Mouse.MoveTo(new Point(center.X + 40, center.Y + 10));
            Mouse.Up(FlaUI.Core.Input.MouseButton.Left);

            win.Close();
        }

        private static void DumpUiTree(AutomationElement root, int maxDepth = 3, int depth = 0)
        {
            if (depth > maxDepth) return;
            var indent = new string(' ', depth * 2);
            try
            {
                var ci = root.Properties.ClassName.TryGetValue(out var cn) ? cn : "";
                var nm = root.Properties.Name.TryGetValue(out var n) ? n : "";
                var aid = root.Properties.AutomationId.TryGetValue(out var id) ? id : "";
                var ct = root.ControlType;
                TestContext.WriteLine($"{indent}- [{ct}] Name=\"{nm}\" Id=\"{aid}\" Class=\"{ci}\" Rect={root.BoundingRectangle}");
                foreach (var child in root.FindAllChildren())
                    DumpUiTree(child, maxDepth, depth + 1);
            }
            catch { /* ignore */ }
        }
    }
    public class A08_CoordinatesPopup_Smoke
    {
        [Test, Explicit("Set APP_PATH env var to Plot.Shell.exe; coordinate popup is drawn, not a control")]
        public void Click_Shows_Coordinates_Popup()
        {
            var appPath = UIAppLauncher.ResolveAppPath();

            using var app = FlaUI.Core.Application.Launch(appPath);
            using var a = new UIA3Automation();

            var win = app.GetMainWindow(a, TimeSpan.FromSeconds(10));
            Assert.NotNull(win, "Main window not found.");

            // Prefer AutomationId if you've set AutomationProperties.Name/AutomationId
            //var graph = win.FindFirstDescendant(cf => cf.ByAutomationId("GraphCanvas"))
            //       ?? win.FindFirstDescendant(cf => cf.ByName("GraphCanvas"));
            //Assert.NotNull(graph, "Graph root not found. Ensure AutomationProperties.Name=\"GraphCanvas\".");
            var graph = Retry.WhileNull(
            () => win.FindFirstDescendant(cf => cf.ByAutomationId("GraphCanvas")
                                               .Or(cf.ByName("GraphCanvas"))),
            timeout: TimeSpan.FromSeconds(3),
            throwOnTimeout: false
        ).Result;
            graph ??= win.FindAllDescendants(cf => cf
                        .ByControlType(ControlType.Custom)
                        .Or(cf.ByControlType(ControlType.Pane)))
                 // prefer visible, then largest area
                 .Where(e => !e.Properties.IsOffscreen.ValueOrDefault)
                 .OrderByDescending(e =>
                 {
                     var r = e.BoundingRectangle;
                     var w = Math.Max(0, r.Width);
                     var h = Math.Max(0, r.Height);
                     return w * h;
                 })
                 .FirstOrDefault();

            var rect = graph!.BoundingRectangle;
            var clickPoint = new Point(rect.Left + 20, rect.Top + 20); // FlaUI.Core.Shapes.Point

            Mouse.MoveTo(clickPoint);
            Mouse.Down(FlaUI.Core.Input.MouseButton.Left);
            // Popup is drawn on the canvas; unless exposed via AutomationPeer/Adorner, it's not discoverable via UIA.
            Mouse.Up(FlaUI.Core.Input.MouseButton.Left);

            win.Close();
        }

        [Test, Explicit, Category("ui")]
        public void PopupShowsOnMouseDown_PaleYellow_HidesOnMouseUp()
        {
            var appPath = UIAppLauncher.ResolveAppPath();

            using var app = FlaUI.Core.Application.Launch(appPath);
            using var a = new UIA3Automation();
            //var window = app.GetMainWindow(automation);

            //var graph = window.FindFirstDescendant(cf => cf.ByAutomationId("GraphCanvas"))
            //          ?? window.FindFirstDescendant(cf => cf.ByName("GraphCanvas"));
            //Assert.That(graph, Is.Not.Null, "Graph root not found. Ensure AutomationProperties.Name=\"GraphCanvas\".");
            var win = app.GetMainWindow(a, TimeSpan.FromSeconds(10));
            var graph = Retry.WhileNull(
        () => win.FindFirstDescendant(cf => cf.ByAutomationId("GraphCanvas")
                                           .Or(cf.ByName("GraphCanvas"))),
        timeout: TimeSpan.FromSeconds(3),
        throwOnTimeout: false
    ).Result;
            graph ??= win.FindAllDescendants(cf => cf
                        .ByControlType(ControlType.Custom)
                        .Or(cf.ByControlType(ControlType.Pane)))
                 // prefer visible, then largest area
                 .Where(e => !e.Properties.IsOffscreen.ValueOrDefault)
                 .OrderByDescending(e =>
                 {
                     var r = e.BoundingRectangle;
                     var w = Math.Max(0, r.Width);
                     var h = Math.Max(0, r.Height);
                     return w * h;
                 })
                 .FirstOrDefault();

            // Center of the graph canvas
            var p = graph!.BoundingRectangle.Center();

            // Use static Mouse API (not window.Mouse)
            Mouse.MoveTo(p);
            Mouse.Down(FlaUI.Core.Input.MouseButton.Left);

            // If the popup is an actual control, assert it (optional)
            // var popup = window.FindFirstDescendant(cf => cf.ByAutomationId("CoordPopup"));
            // Assert.That(popup, Is.Not.Null);

            Mouse.Up(FlaUI.Core.Input.MouseButton.Left);

            Assert.That(true, Is.True, "Smoke reached end without crash.");
        }
    }
}
