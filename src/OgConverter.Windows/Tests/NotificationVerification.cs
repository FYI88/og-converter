using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using OgConverter.Views;

namespace OgConverter.Tests
{
    /// <summary>Several notifications at once: none covers another, and open ones never move. Needs the UI thread.</summary>
    internal static class NotificationVerification
    {
        public static void Run()
        {
            Console.WriteLine("[28] Notifications");
            var open = new List<ToastNotificationWindow>();
            ToastNotificationWindow Show()
            {
                var toast = new ToastNotificationWindow();
                toast.ShowProgress("Converting…", "clip.mp4", () => { });
                open.Add(toast);
                return toast;
            }

            try
            {
                var first = Show();
                var second = Show();
                var third = Show();
                CheckLayout(open);

                Rect freed = Bounds(second), firstAt = Bounds(first), thirdAt = Bounds(third);
                second.Close();
                open.Remove(second);
                if (Bounds(first) != firstAt || Bounds(third) != thirdAt) throw new Exception("Closing a notification moved the others");
                if (Bounds(Show()) != freed) throw new Exception("A new notification should take the free place");

                // More than fit above each other: further columns, still on the screen
                while (open.Count < 14) Show();
                CheckLayout(open);
                Console.WriteLine($"     {open.Count} at once: none overlap, all on the screen");
            }
            finally
            {
                open.ForEach(t => t.Close());
            }
        }

        private static Rect Bounds(Window w) => new(w.Left, w.Top, w.Width, w.Height);

        private static void CheckLayout(List<ToastNotificationWindow> toasts)
        {
            // The cards themselves: the window leaves 12 px around for the shadow, which may overlap
            var cards = toasts.Select(t => Rect.Inflate(Bounds(t), -12, -12)).ToList();
            for (int i = 0; i < cards.Count; i++)
            {
                if (!SystemParameters.WorkArea.Contains(cards[i])) throw new Exception($"Notification {i + 1} is off the screen: {cards[i]}");
                for (int j = 0; j < i; j++)
                {
                    if (cards[i].IntersectsWith(cards[j])) throw new Exception($"Notifications {j + 1} and {i + 1} cover each other");
                }
            }
        }
    }
}
