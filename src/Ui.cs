global using System.Windows;
global using System.Windows.Controls;
global using System.Windows.Controls.Primitives;
global using System.Windows.Input;
global using System.Windows.Media;
global using static MaCapture.Ui;
global using static System.Windows.VerticalAlignment;
global using static System.Windows.HorizontalAlignment;
using System.Windows.Automation;
using System.Windows.Media.Effects;

namespace MaCapture;

static partial class Ui
{
    internal const string Ink = "#34445f", Violet = "#603bc5", Edge = "#d8deec", White = "#fff";
    internal static readonly FontWeight Bold = FontWeights.Bold, Semi = FontWeights.SemiBold, Heavy = FontWeights.ExtraBold;
    internal static SolidColorBrush BrushOf(string value) => new((Color)ColorConverter.ConvertFromString(value));
    internal static LinearGradientBrush Fade(string from, string to, int angle = 90) =>
        new(BrushOf(from).Color, BrushOf(to).Color, angle);

    internal static T Size<T>(T e, double w, double h) where T : FrameworkElement
    {
        if (w > 0) e.Width = w;
        if (h > 0) e.Height = h;
        return e;
    }

    internal static T Pad<T>(this T e, double l, double t = 0, double r = 0, double b = 0) where T : FrameworkElement
    {
        e.Margin = new(l, t, r, b);
        return e;
    }

    internal static TextBlock Label(string text, double size = 12, string color = Ink, FontWeight? weight = null) =>
        new()
        {
            Text = text,
            FontSize = size,
            Foreground = BrushOf(color),
            FontWeight = weight ?? FontWeights.Normal,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        };

    internal static StackPanel Stack(params UIElement[] items)
    {
        var p = new StackPanel();
        foreach (var e in items) p.Children.Add(e);
        return p;
    }

    internal static StackPanel Row(params UIElement[] items)
    {
        var p = Stack(items);
        p.Orientation = Orientation.Horizontal;
        p.VerticalAlignment = VerticalAlignment.Center;
        return p;
    }

    // Le dernier enfant prend la place restante.
    internal static DockPanel Docked(Dock side, params UIElement[] items)
    {
        var panel = new DockPanel();
        foreach (var e in items) { DockPanel.SetDock(e, side); panel.Children.Add(e); }
        return panel;
    }

    internal static Border Box(UIElement? content, string bg = White, double radius = 0, string? edge = null, double padding = 0) =>
        new()
        {
            Child = content,
            Background = BrushOf(bg),
            CornerRadius = new(radius),
            Padding = new(padding),
            BorderBrush = edge == null ? null : BrushOf(edge),
            BorderThickness = new(edge == null ? 0 : 1)
        };

    internal static void Shadow(FrameworkElement e, double blur = 11, double depth = 3, double opacity = .08) =>
        e.Effect = new DropShadowEffect
        {
            ShadowDepth = depth,
            BlurRadius = blur,
            Direction = 270,
            Color = BrushOf("#35466e").Color,
            Opacity = opacity
        };

    internal static Border Logo(double side) => Size(new Border
    {
        Background = Fade("#55c9f2", "#2867d6", 50),
        CornerRadius = new(side * .26),
        Child = Icon(Symbol.Logo, side == 72 ? 54 : Math.Round(side * .78), White)
    }, side, side);

    internal static Button Btn(string name, object face, Action action, double w = 0, double h = 0,
        string bg = "Transparent", string? edge = null, double radius = 9)
    {
        var button = Size(new Button
        {
            Content = face,
            Tag = new CornerRadius(radius),
            Background = BrushOf(bg),
            BorderBrush = edge == null ? null : BrushOf(edge),
            BorderThickness = new(edge == null ? 0 : 1),
            HorizontalContentAlignment = HorizontalAlignment.Center
        }, w, h);
        AutomationProperties.SetName(button, name);
        button.Click += (_, _) => action();
        return button;
    }

    internal static Button ActionButton(string name, Action action, bool primary = false)
    {
        var b = Btn(name, Label(name, 13, primary ? White : "#60587c", Bold), action, 0, 37,
            primary ? "#7961d4" : White, primary ? null : "#dfe1ec");
        b.Padding = new Thickness(12, 0, 12, 0);
        return b;
    }

    internal static Button IconButton(Symbol i, string name, Action action, int side = 34, string color = "#50627e")
    {
        var b = Btn(name, Icon(i, 19, color), action, side, side);
        b.ToolTip = name;
        return b;
    }

    internal static ScrollViewer Scroll(UIElement e, bool horizontal = false) => new()
    {
        Content = e,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        Focusable = false,
        HorizontalScrollBarVisibility = horizontal ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled
    };

    internal static TextBox Input(string name, string value = "", string hint = "", bool multi = false)
    {
        var t = new TextBox
        {
            FontSize = 12,
            Foreground = BrushOf("#29364d"),
            Text = value,
            Tag = hint,
            VerticalContentAlignment = multi ? Top : VerticalAlignment.Center,
            AcceptsReturn = multi,
            TextWrapping = multi ? TextWrapping.Wrap : TextWrapping.NoWrap,
            VerticalScrollBarVisibility = multi ? ScrollBarVisibility.Auto : ScrollBarVisibility.Hidden
        };
        AutomationProperties.SetName(t, name);
        return t;
    }

    internal static Border Field(UIElement content, int height = 38, string bg = "#fcfdff")
    {
        var frame = Size(Box(content, bg, 10, "#d4ddec"), 0, height);
        frame.Padding = new(9, 6, 9, 6);
        frame.IsKeyboardFocusWithinChanged += (_, _) => frame.BorderBrush = BrushOf(frame.IsKeyboardFocusWithin ? "#9578e7" : "#d4ddec");
        return frame;
    }

    internal static void Menu(FrameworkElement owner, IEnumerable<(string label, Action click)> options, bool above = false)
    {
        var items = Stack();
        var panel = Box(items, White, 11, Edge, 5);
        Shadow(panel);
        var popup = new Popup
        {
            PlacementTarget = owner,
            Placement = above ? PlacementMode.Top : PlacementMode.Bottom,
            AllowsTransparency = true,
            StaysOpen = false,
            Child = panel.Pad(7, 7, 7, 7)
        };
        foreach (var (label, click) in options)
        {
            var b = Btn(label, Label(label).Pad(10, 0, 10), () => { popup.IsOpen = false; owner.Focus(); click(); }, 0, 34);
            b.HorizontalContentAlignment = Left;
            items.Children.Add(b);
        }
        if (above)
        {
            panel.Width = 180;
            popup.HorizontalOffset = owner.ActualWidth - panel.Width - 7;
        }
        panel.MaxHeight = 340;
        panel.Child = null;
        panel.Child = Scroll(items);
        panel.MinWidth = Math.Max(125, owner.ActualWidth);
        panel.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) { popup.IsOpen = false; owner.Focus(); e.Handled = true; }
            if (e.Key is Key.Up or Key.Down)
            {
                (Keyboard.FocusedElement as UIElement)?.MoveFocus(new TraversalRequest(e.Key == Key.Up ? FocusNavigationDirection.Previous : FocusNavigationDirection.Next));
                e.Handled = true;
            }
        };
        KeyboardNavigation.SetTabNavigation(panel, KeyboardNavigationMode.Cycle);
        popup.Opened += (_, _) => items.Children[0].Focus();
        popup.IsOpen = true;
    }

    internal static Button Choice(string name, string current, IEnumerable<string> values, Action<string> change,
        int w = 0, int h = 40, Symbol? icon = null, TextBlock? display = null)
    {
        var caption = display ?? Label(current, icon == null ? 12 : 11, "#4d5a78", icon == null ? FontWeights.Normal : Bold);
        return ChoiceButton(name, caption, b => Menu(b, values.Select(value => (value, (Action)(() =>
        {
            caption.Text = value;
            change(value);
        })))), w, h, icon);
    }

    internal static Button ChoiceButton(string name, TextBlock caption, Action<Button> open,
        int w = 0, int h = 40, Symbol? icon = null)
    {
        var content = Docked(Dock.Right, Icon(Symbol.Down, 14, "#8591a8"), caption);
        if (icon != null) content = Docked(Dock.Left, Icon(icon.Value, 16, "#69718b").Pad(0, 0, 4), content);
        Button b = null!;
        b = Btn(name, content, () => open(b), w, h, icon == null ? "#fcfdff" : White, Edge, 10);
        b.Padding = new(8, 0, 8, 0);
        b.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        return b;
    }
}
