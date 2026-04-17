using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Tulpep.NotificationWindow;

namespace PizzaOrderMonitoringSystem
{
    public static class LowStockNotification
    {
        private static readonly object SyncLock = new object();
        private static PopupNotifier _activePopup;

        public static void Show(List<IngredientRecord> lowStockItems)
        {
            if (lowStockItems == null || lowStockItems.Count == 0)
            {
                return;
            }

            List<IngredientRecord> insufficientItems = lowStockItems
                .Where(item => item.QuantityInStock <= 0m)
                .ToList();
            List<IngredientRecord> lowItems = lowStockItems
                .Where(item => item.QuantityInStock > 0m && item.QuantityInStock <= item.ReorderLevel)
                .ToList();

            string title;
            string body;

            if (insufficientItems.Count > 0 && lowItems.Count > 0)
            {
                title = "Stock Alerts";
                body = "Insufficient: " + string.Join(", ", insufficientItems.Select(i => i.Name))
                    + "\nLow stock: " + string.Join(", ", lowItems.Select(i => i.Name));
            }
            else if (insufficientItems.Count > 0)
            {
                title = insufficientItems.Count == 1
                    ? "Insufficient Stock Alert"
                    : string.Format("{0} Ingredients Insufficient", insufficientItems.Count);
                body = string.Join(", ", insufficientItems.Select(i => i.Name));
            }
            else
            {
                title = lowItems.Count == 1
                    ? "Low Stock Alert"
                    : string.Format("{0} Ingredients Low on Stock", lowItems.Count);
                body = string.Join(", ", lowItems.Select(i => i.Name));
            }

            ShowPopup(title, body);
        }

        private static void ShowPopup(string title, string body)
        {
            lock (SyncLock)
            {
                if (_activePopup != null)
                {
                    _activePopup.Dispose();
                    _activePopup = null;
                }

                PopupNotifier popup = new PopupNotifier
                {
                    TitleText = title,
                    ContentText = body,
                    IsRightToLeft = false,
                    Size = new Size(350, 100),
                    BodyColor = Color.FromArgb(255, 250, 240),
                    TitleColor = Color.FromArgb(180, 40, 30),
                    ContentColor = Color.FromArgb(80, 80, 80),
                    BorderColor = Color.FromArgb(220, 80, 60),
                    HeaderColor = Color.FromArgb(220, 80, 60),
                    AnimationDuration = 500,
                    Delay = 5000,
                    TitleFont = new Font("Segoe UI", 10f, FontStyle.Bold),
                    ContentFont = new Font("Segoe UI", 9f, FontStyle.Regular),
                    ShowCloseButton = true,
                    ContentPadding = new Padding(8),
                    TitlePadding = new Padding(8, 4, 8, 0),
                    ImagePadding = new Padding(10, 10, 0, 0),
                    Image = SystemIcons.Warning.ToBitmap()
                };

                _activePopup = popup;
                popup.Popup();

                RepositionToBottomLeft(popup);
            }
        }

        /// <summary>
        /// Moves the Tulpep popup window from its default bottom-right position
        /// to the bottom-left corner of the primary screen's working area.
        /// </summary>
        private static void RepositionToBottomLeft(PopupNotifier popup)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form.GetType().Name == "PopupNotifierForm")
                {
                    Rectangle workArea = Screen.PrimaryScreen.WorkingArea;
                    form.Left = workArea.Left + 8;
                    break;
                }
            }
        }
    }
}
