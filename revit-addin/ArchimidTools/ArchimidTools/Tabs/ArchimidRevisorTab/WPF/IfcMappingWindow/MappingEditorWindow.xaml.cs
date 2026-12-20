using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ArchimidTools
{
    public partial class MappingEditorWindow : Window
    {
        public List<KeyValuePair<string, string>> EditableMapping { get; set; }

        public MappingEditorWindow(Dictionary<string, string> mapping)
        {
            InitializeComponent();
            EditableMapping = mapping.ToList();
            MappingGrid.ItemsSource = EditableMapping;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var updated = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var kv in EditableMapping)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                    updated[kv.Key] = kv.Value;
            }

            MappingStore.Save(updated);
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
