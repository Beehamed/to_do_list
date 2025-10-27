// /c:/Users/Damian/Desktop/to-do-list/Style.cs
// Resurse stil pentru o aplicație To-Do cu tonuri calde pastelate.
// Folosește CreateResourceDictionary() și adaugă rezultatul la Application.Current.Resources
// (ex: Application.Current.Resources.MergedDictionaries.Add(ToDoStyle.CreateResourceDictionary());)

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace ToDoApp.Styles
{
    public static class ToDoStyle
    {
        public static ResourceDictionary CreateResourceDictionary()
        {
            var rd = new ResourceDictionary();

            // --- Brushes & colors ---
            var bgGradient = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops = new GradientStopCollection
                {
                    new GradientStop((Color)ColorConverter.ConvertFromString("#ffd6a5"), 0.0),
                    new GradientStop((Color)ColorConverter.ConvertFromString("#ffcad4"), 1.0)
                }
            };
            rd["AppBackground"] = bgGradient;

            rd["CardBackground"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fffaf3")); // crem-light
            rd["CardShadowColor"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffd1b3"));

            rd["ButtonPink"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffdbe6"));
            rd["ButtonPinkHover"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffb3c6"));

            rd["ButtonPeach"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffd3b6"));
            rd["ButtonPeachHover"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffb88c"));

            rd["ButtonLavender"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e6d4ff"));
            rd["ButtonLavenderHover"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#cdb4ff"));

            rd["TaskBg"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffffff"));
            rd["TaskCompletedBg"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f0f0f0"));
            rd["TaskText"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222222"));
            rd["TaskTextCompleted"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9a9a9a"));

            // Font family (try Poppins, fallback to Segoe UI)
            rd["AppFontFamily"] = new FontFamily("Poppins, Segoe UI, Sans-Serif");

            // --- Card / Container Style ---
            var cardStyle = new Style(typeof(Border));
            cardStyle.Setters.Add(new Setter(Border.BackgroundProperty, rd["CardBackground"]));
            cardStyle.Setters.Add(new Setter(Border.CornerRadiusProperty, new CornerRadius(14)));
            cardStyle.Setters.Add(new Setter(Border.PaddingProperty, new Thickness(16)));
            cardStyle.Setters.Add(new Setter(Border.SnapsToDevicePixelsProperty, true));
            cardStyle.Setters.Add(new Setter(Border.EffectProperty, new DropShadowEffect
            {
                Color = ((SolidColorBrush)rd["CardShadowColor"]).Color,
                BlurRadius = 12,
                ShadowDepth = 4,
                Opacity = 0.28
            }));
            rd["CardStyle"] = cardStyle;

            // --- Rounded small button style (default uses pink) ---
            var roundedButtonStyle = new Style(typeof(Button));
            roundedButtonStyle.Setters.Add(new Setter(Control.FontFamilyProperty, rd["AppFontFamily"]));
            roundedButtonStyle.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.Black));
            roundedButtonStyle.Setters.Add(new Setter(Control.BackgroundProperty, rd["ButtonPink"]));
            roundedButtonStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(10, 6, 10, 6)));
            roundedButtonStyle.Setters.Add(new Setter(Control.BorderBrushProperty, Brushes.Transparent));
            roundedButtonStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0)));
            roundedButtonStyle.Setters.Add(new Setter(Control.CursorProperty, System.Windows.Input.Cursors.Hand));
            roundedButtonStyle.Setters.Add(new Setter(FrameworkElement.HeightProperty, Double.NaN));
            roundedButtonStyle.Setters.Add(new Setter(FrameworkElement.MinWidthProperty, 36.0));

            // Template for rounded pill button
            var borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(999));
            borderFactory.SetValue(Border.SnapsToDevicePixelsProperty, true);
            borderFactory.SetBinding(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            borderFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
            borderFactory.SetValue(Border.MarginProperty, new TemplateBindingExtension(Control.MarginProperty));
            borderFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            borderFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            borderFactory.SetValue(FrameworkElement.NameProperty, "border");

            var contentPresenterFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentPresenterFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentPresenterFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            contentPresenterFactory.SetValue(ContentPresenter.RecognizesAccessKeyProperty, true);
            contentPresenterFactory.SetBinding(ContentPresenter.ContentProperty, new TemplateBindingExtension(ContentControl.ContentProperty));
            borderFactory.AppendChild(contentPresenterFactory);

            var buttonTemplate = new ControlTemplate(typeof(Button))
            {
                VisualTree = borderFactory
            };

            // Hover trigger inside template: change border background to hover color
            var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            // default hover will use pink hover; if user overrides Background to peach/lavender they'll get that color unless they set Background explicitly
            hoverTrigger.Setters.Add(new Setter(Border.BackgroundProperty, rd["ButtonPinkHover"], "border"));
            buttonTemplate.Triggers.Add(hoverTrigger);

            roundedButtonStyle.Setters.Add(new Setter(Control.TemplateProperty, buttonTemplate));
            rd["RoundedButtonStyle"] = roundedButtonStyle;

            // --- Alternate small button styles (peach, lavender) that base on rounded button ---
            var peachButton = new Style(typeof(Button), roundedButtonStyle);
            peachButton.Setters.Add(new Setter(Control.BackgroundProperty, rd["ButtonPeach"]));
            // override hover inside a new template (since Template trigger used pinkHover previously) -> reuse template but change trigger value by replacing template
            var peachTemplate = buttonTemplate.Clone();
            peachTemplate.Triggers.Clear();
            var peachHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            peachHover.Setters.Add(new Setter(Border.BackgroundProperty, rd["ButtonPeachHover"], "border"));
            peachTemplate.Triggers.Add(peachHover);
            peachButton.Setters.Add(new Setter(Control.TemplateProperty, peachTemplate));
            rd["RoundedButtonPeach"] = peachButton;

            var lavenderButton = new Style(typeof(Button), roundedButtonStyle);
            lavenderButton.Setters.Add(new Setter(Control.BackgroundProperty, rd["ButtonLavender"]));
            var lavTemplate = buttonTemplate.Clone();
            lavTemplate.Triggers.Clear();
            var lavHover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            lavHover.Setters.Add(new Setter(Border.BackgroundProperty, rd["ButtonLavenderHover"], "border"));
            lavTemplate.Triggers.Add(lavHover);
            lavenderButton.Setters.Add(new Setter(Control.TemplateProperty, lavTemplate));
            rd["RoundedButtonLavender"] = lavenderButton;

            // --- Task (ListBoxItem) style: rounded item with spacing ---
            var listItemStyle = new Style(typeof(ListBoxItem));
            // remove default highlighting visuals
            listItemStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
            listItemStyle.Setters.Add(new Setter(Control.MarginProperty, new Thickness(0, 6, 0, 6)));
            listItemStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
            listItemStyle.Setters.Add(new Setter(Control.FontFamilyProperty, rd["AppFontFamily"]));
            // Template: Border (rounded) -> ContentPresenter
            var liBorder = new FrameworkElementFactory(typeof(Border));
            liBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
            liBorder.SetValue(Border.BackgroundProperty, rd["TaskBg"]);
            liBorder.SetValue(Border.PaddingProperty, new Thickness(12, 10, 12, 10));
            liBorder.SetValue(Border.SnapsToDevicePixelsProperty, true);
            liBorder.SetValue(FrameworkElement.NameProperty, "liBorder");

            var liPresenter = new FrameworkElementFactory(typeof(ContentPresenter));
            liPresenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
            liPresenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            liPresenter.SetBinding(ContentPresenter.ContentProperty, new TemplateBindingExtension(ContentControl.ContentProperty));
            liBorder.AppendChild(liPresenter);

            var liTemplate = new ControlTemplate(typeof(ListBoxItem)) { VisualTree = liBorder };

            // Selected trigger: subtle change
            var selTrigger = new Trigger { Property = ListBoxItem.IsSelectedProperty, Value = true };
            selTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff2e6")), "liBorder"));
            liTemplate.Triggers.Add(selTrigger);

            listItemStyle.Setters.Add(new Setter(Control.TemplateProperty, liTemplate));
            rd["TaskListItemStyle"] = listItemStyle;

            // --- Task text style (normal + completed) ---
            var taskText = new Style(typeof(TextBlock));
            taskText.Setters.Add(new Setter(TextBlock.FontFamilyProperty, rd["AppFontFamily"]));
            taskText.Setters.Add(new Setter(TextBlock.ForegroundProperty, rd["TaskText"]));
            taskText.Setters.Add(new Setter(TextBlock.FontSizeProperty, 14.0));
            rd["TaskTextStyle"] = taskText;

            var taskTextCompleted = new Style(typeof(TextBlock), taskText);
            taskTextCompleted.Setters.Add(new Setter(TextBlock.ForegroundProperty, rd["TaskTextCompleted"]));
            // use TextDecorations to strike-through
            taskTextCompleted.Setters.Add(new Setter(TextBlock.TextDecorationsProperty, TextDecorations.Strikethrough));
            rd["TaskTextCompletedStyle"] = taskTextCompleted;

            // --- Useful layout helpers ---
            rd["AppPadding"] = new Thickness(20);
            rd["AppCornerRadius"] = new CornerRadius(12);

            return rd;
        }

        // Noua functie ceruta: Stilizare pentru elementul #searchInput
        // - lățime 100% (stretch)
        // - colțuri rotunjite
        // - padding mic
        // - box-shadow subtil
        public static void Stilizare(FrameworkElement searchInput)
        {
            if (searchInput == null) return;

            // lățime 100% (Folosește Stretch și Width = Auto)
            searchInput.HorizontalAlignment = HorizontalAlignment.Stretch;
            searchInput.Width = Double.NaN;

            // aplică efectul comun (box-shadow subtil)
            searchInput.Effect = new DropShadowEffect
            {
                Color = Colors.Black,
                BlurRadius = 8,
                ShadowDepth = 2,
                Opacity = 0.10
            };

            // dacă este un Control (ex: TextBox), aplică padding și un template cu colțuri rotunjite
            if (searchInput is Control ctrl)
            {
                ctrl.Padding = new Thickness(10, 6, 10, 6);
                ctrl.BorderThickness = new Thickness(0);
                // Background ușor crem pentru contrast
                ctrl.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
                ctrl.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222222"));
                ctrl.FontFamily = new FontFamily("Poppins, Segoe UI, Sans-Serif");

                // Dacă e TextBox, folosim template care conține PART_ContentHost (necesar pentru editing)
                if (ctrl is TextBox)
                {
                    var borderFactory = new FrameworkElementFactory(typeof(Border));
                    borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
                    borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
                    borderFactory.SetValue(Border.SnapsToDevicePixelsProperty, true);
                    borderFactory.SetValue(FrameworkElement.NameProperty, "searchBorder");

                    var contentHost = new FrameworkElementFactory(typeof(ScrollViewer));
                    contentHost.SetValue(FrameworkElement.NameProperty, "PART_ContentHost");
                    contentHost.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Hidden);
                    contentHost.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Hidden);
                    contentHost.SetValue(ScrollViewer.MarginProperty, new Thickness(0));
                    borderFactory.AppendChild(contentHost);

                    var tbTemplate = new ControlTemplate(typeof(TextBox)) { VisualTree = borderFactory };

                    // Focus visual: puțin glow
                    var focusTrigger = new Trigger { Property = UIElement.IsKeyboardFocusedProperty, Value = true };
                    focusTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffffff")), "searchBorder"));
                    focusTrigger.Setters.Add(new Setter(Border.BorderThicknessProperty, new Thickness(1), "searchBorder"));
                    tbTemplate.Triggers.Add(focusTrigger);

                    var style = new Style(typeof(TextBox));
                    style.Setters.Add(new Setter(Control.TemplateProperty, tbTemplate));
                    style.Setters.Add(new Setter(Control.PaddingProperty, ctrl.Padding));
                    style.Setters.Add(new Setter(Control.FontFamilyProperty, ctrl.FontFamily));
                    style.Setters.Add(new Setter(Control.BackgroundProperty, ctrl.Background));
                    style.Setters.Add(new Setter(Control.BorderThicknessProperty, ctrl.BorderThickness));
                    style.Setters.Add(new Setter(Control.EffectProperty, searchInput.Effect));

                    ctrl.Style = style;
                }
                else
                {
                    // pentru alte controale doar aplicăm colțuri printr-un wrapper vizual nu este trivial;
                    // ca fallback setăm un Background deja rotunjit printr-un Border manual în XAML sau folosiți stiluri predefinite.
                }
            }
        }
    }
}