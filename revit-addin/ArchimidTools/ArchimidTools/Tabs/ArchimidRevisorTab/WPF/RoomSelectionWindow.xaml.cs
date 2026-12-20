using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace ArchimidTools
{
    public partial class RoomSelectionWindow : Window
    {
        public ObservableCollection<RoomSelectionData> RoomsData { get; set; }
        public ObservableCollection<RoomSelectionData> FilteredRooms { get; set; }

        private UIDocument UiDoc;
        private List<ElementId> CopiedElements = new List<ElementId>();

        public RoomSelectionWindow(List<RoomSelectionData> roomsData, UIDocument uiDoc)
        {
            InitializeComponent();

            RoomsData = new ObservableCollection<RoomSelectionData>(roomsData);
            FilteredRooms = new ObservableCollection<RoomSelectionData>(RoomsData);

            UiDoc = uiDoc;
            DataContext = this;
        }

        // فلترة الريوم بالاسم أو الرقم
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = (sender as System.Windows.Controls.TextBox).Text.ToLower();

            FilteredRooms.Clear();
            foreach (var room in RoomsData)
            {
                if (room.RoomName.ToLower().Contains(filter) || room.RoomNumber.ToLower().Contains(filter))
                    FilteredRooms.Add(room);
            }
        }

        // Check All (rooms + categories)
        private void CheckAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var room in RoomsData)
            {
                room.IsChecked = true;
                if (room.Categories != null)
                    foreach (var cat in room.Categories)
                        cat.IsChecked = true;
            }
            RoomsListView.Items.Refresh();
        }

        // Check None (rooms + categories)
        private void CheckNone_Click(object sender, RoutedEventArgs e)
        {
            foreach (var room in RoomsData)
            {
                room.IsChecked = false;
                if (room.Categories != null)
                    foreach (var cat in room.Categories)
                        cat.IsChecked = false;
            }
            RoomsListView.Items.Refresh();
        }

        private List<ElementId> GetSelectedElements(RoomSelectionData room)
        {
            List<ElementId> ids = new List<ElementId>();
            if (!room.IsChecked) return ids;

            foreach (var el in room.Elements)
            {
                if (room.Categories != null && room.Categories.Count > 0)
                {
                    bool catChecked = room.Categories.Exists(c => c.IsChecked &&
                                                                  c.Category == (BuiltInCategory)el.Category.Id.IntegerValue);
                    if (!catChecked) continue;
                }
                ids.Add(el.Id);
            }
            return ids;
        }

        private void Select_Checked_Click(object sender, RoutedEventArgs e)
        {
            List<ElementId> idsToSelect = new List<ElementId>();
            foreach (var room in RoomsData)
                idsToSelect.AddRange(GetSelectedElements(room));

            UiDoc.Selection.SetElementIds(idsToSelect);
        }

        private void SelectSingleRoom_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is RoomSelectionData room)
            {
                List<ElementId> idsToSelect = GetSelectedElements(room);
                UiDoc.Selection.SetElementIds(idsToSelect);
            }
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            CopiedElements.Clear();
            foreach (var room in RoomsData)
                CopiedElements.AddRange(GetSelectedElements(room));

            MessageBox.Show($"{CopiedElements.Count} elements copied (logical copy only).");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            List<ElementId> idsToDelete = new List<ElementId>();
            foreach (var room in RoomsData)
                idsToDelete.AddRange(GetSelectedElements(room));

            if (idsToDelete.Count == 0) return;

            Document doc = UiDoc.Document;
            using (Transaction t = new Transaction(doc, "Delete Elements"))
            {
                t.Start();
                doc.Delete(idsToDelete);
                t.Commit();
            }

            MessageBox.Show($"{idsToDelete.Count} elements deleted.");
        }
    }
}
