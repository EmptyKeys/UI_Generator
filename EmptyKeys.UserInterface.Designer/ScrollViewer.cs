using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Implements Scroll Viewer helper with custom attached property, this is fake designer class
    /// </summary>
    public static class ScrollViewer
    {
        private static Type typeOfThis = typeof(ScrollViewer);

        /// <summary>
        /// Gets the action.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static ScrollViewerAction GetAction(DependencyObject obj)
        {
            return (ScrollViewerAction)obj.GetValue(ActionProperty);
        }

        /// <summary>
        /// Sets the action.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The value.</param>
        public static void SetAction(DependencyObject obj, ScrollViewerAction value)
        {
            obj.SetValue(ActionProperty, value);
        }

        /// <summary>
        /// The action property
        /// </summary>
        public static readonly DependencyProperty ActionProperty =
            DependencyProperty.RegisterAttached("Action", typeof(ScrollViewerAction), typeOfThis,
            new FrameworkPropertyMetadata(ScrollViewerAction.None, FrameworkPropertyMetadataOptions.None, new PropertyChangedCallback(OnActionChanged)));

        private static void OnActionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {            
        }

        /// <summary>
        /// The scroll point property
        /// </summary>
        public static readonly DependencyProperty ScrollPointProperty =
            DependencyProperty.RegisterAttached("ScrollPoint", typeof(Point), typeOfThis,
            new FrameworkPropertyMetadata(new Point()));

        /// <summary>
        /// Gets the scroll point.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static Point GetScrollPoint(DependencyObject obj)
        {
            return (Point)obj.GetValue(ScrollPointProperty);
        }

        /// <summary>
        /// Sets the scroll point.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The value.</param>
        public static void SetScrollPoint(DependencyObject obj, Point value)
        {
            obj.SetValue(ScrollPointProperty, value);
        }

        /// <summary>
        /// The is mouse wheel enabled property
        /// </summary>
        public static readonly DependencyProperty IsMouseWheelEnabledProperty =
            DependencyProperty.RegisterAttached("IsMouseWheelEnabled", typeof(bool), typeof(ScrollViewer),
            new FrameworkPropertyMetadata(true));

        /// <summary>
        /// Gets the is mouse wheel enabled.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static bool GetIsMouseWheelEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsMouseWheelEnabledProperty);
        }

        /// <summary>
        /// Sets the is mouse wheel enabled.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">if set to <c>true</c> [value].</param>
        public static void SetIsMouseWheelEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(IsMouseWheelEnabledProperty, value);
        }

        /// <summary>
        /// The panning deceleration rate property: the fraction of its speed the content gliding after a drag keeps
        /// each millisecond
        /// </summary>
        public static readonly DependencyProperty PanningDecelerationRateProperty =
            DependencyProperty.RegisterAttached("PanningDecelerationRate", typeof(double), typeOfThis,
            new FrameworkPropertyMetadata(0.995));

        /// <summary>
        /// Gets the panning deceleration rate.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static double GetPanningDecelerationRate(DependencyObject obj)
        {
            return (double)obj.GetValue(PanningDecelerationRateProperty);
        }

        /// <summary>
        /// Sets the panning deceleration rate.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The value.</param>
        public static void SetPanningDecelerationRate(DependencyObject obj, double value)
        {
            obj.SetValue(PanningDecelerationRateProperty, value);
        }

        /// <summary>
        /// The panning overscroll property: how far, in pixels, the content can be stretched past its edges
        /// </summary>
        public static readonly DependencyProperty PanningOverscrollProperty =
            DependencyProperty.RegisterAttached("PanningOverscroll", typeof(double), typeOfThis,
            new FrameworkPropertyMetadata(120.0));

        /// <summary>
        /// Gets the panning overscroll.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static double GetPanningOverscroll(DependencyObject obj)
        {
            return (double)obj.GetValue(PanningOverscrollProperty);
        }

        /// <summary>
        /// Sets the panning overscroll.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The value.</param>
        public static void SetPanningOverscroll(DependencyObject obj, double value)
        {
            obj.SetValue(PanningOverscrollProperty, value);
        }

        /// <summary>
        /// The gamepad scroll speed property: pixels per second at full deflection of the right thumb stick
        /// </summary>
        public static readonly DependencyProperty GamepadScrollSpeedProperty =
            DependencyProperty.RegisterAttached("GamepadScrollSpeed", typeof(double), typeOfThis,
            new FrameworkPropertyMetadata(1200.0));

        /// <summary>
        /// Gets the gamepad scroll speed.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static double GetGamepadScrollSpeed(DependencyObject obj)
        {
            return (double)obj.GetValue(GamepadScrollSpeedProperty);
        }

        /// <summary>
        /// Sets the gamepad scroll speed.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The value.</param>
        public static void SetGamepadScrollSpeed(DependencyObject obj, double value)
        {
            obj.SetValue(GamepadScrollSpeedProperty, value);
        }
    }
}
