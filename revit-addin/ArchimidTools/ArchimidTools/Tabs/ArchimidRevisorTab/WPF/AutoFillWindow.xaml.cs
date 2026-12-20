using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace ArchimidTools
{
    public partial class AutoFillWindow : Window
    {
        // صف للعرض يحافظ على المرجع للـ Room
        private class RoomRow
        {
            public Room RoomRef { get; set; }
            public int Id { get; set; }
            public string Name { get; set; }
            public string Number { get; set; }
            public double Area { get; set; } // m²
        }

        private ObservableCollection<RoomRow> _rows;
        private ICollectionView _view;

        public AutoFillWindow()
        {
            InitializeComponent();

            var rooms = AutoFillRoomFinishesCommand.GetRooms();

            // ثابت تحويل قدم مربع -> متر مربع (Revit internal للـ Area = ft²)
            const double FT2_TO_M2 = 0.09290304;

            _rows = new ObservableCollection<RoomRow>(
                rooms.Select(r => new RoomRow
                {
                    RoomRef = r,
                    Id = r.Id.IntegerValue,
                    Name = r.LookupParameter("Name")?.AsString() ?? "<Unnamed>",
                    Number = r.LookupParameter("Number")?.AsString() ?? "<NoNumber>",
                    Area = Math.Round((r.LookupParameter("Area")?.AsDouble() ?? 0.0) * FT2_TO_M2, 2)
                })
            );

            _view = CollectionViewSource.GetDefaultView(_rows);
            RoomsGrid.ItemsSource = _view;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = (SearchBox.Text ?? string.Empty).Trim().ToLower();

            if (string.IsNullOrEmpty(filter))
            {
                _view.Filter = null;
            }
            else
            {
                _view.Filter = (obj) =>
                {
                    var row = obj as RoomRow;
                    if (row == null) return false;
                    return (row.Name ?? string.Empty).ToLower().Contains(filter)
                        || (row.Number ?? string.Empty).ToLower().Contains(filter);
                };
            }

            _view.Refresh();
        }

        private void FillBtn_Click(object sender, RoutedEventArgs e)
        {
            var row = RoomsGrid.SelectedItem as RoomRow;
            if (row == null)
            {
                TaskDialog.Show("Room Finishes", "Please select a room first.");
                return;
            }

            var categories = new List<BuiltInCategory>();
            if (WallChk.IsChecked == true) categories.Add(BuiltInCategory.OST_Walls);
            if (FloorChk.IsChecked == true) categories.Add(BuiltInCategory.OST_Floors);
            if (CeilingChk.IsChecked == true) categories.Add(BuiltInCategory.OST_Ceilings);

            if (categories.Count == 0)
            {
                TaskDialog.Show("Room Finishes", "Please select at least one category (Walls/Floors/Ceilings).");
                return;
            }

            string selectedParam = ((ComboBoxItem)ParamChoice.SelectedItem).Content.ToString();

            AutoFillRoomFinishesCommand.FillRoomFinishes(row.RoomRef, categories, selectedParam);

            TaskDialog.Show("Room Finishes", $"Room '{row.Name}' filled!");
            this.Close();
        }
    }
}
