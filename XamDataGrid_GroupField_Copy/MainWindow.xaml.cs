using Infragistics.Windows.DataPresenter;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace XamDataGrid_GroupField_Copy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var testData = new ObservableCollection<TestData>();

            for (var i = 0; i < 20; i++)
            {
                testData.Add(new TestData
                {
                    AAA = "A" + i,
                    B1 = "B" + i,
                    B2 = "B" + (i + 1),
                    CCC = "C" + i,
                    D1 = "D" + i,
                    D2 = "D" + (i + 1),
                    EEE = "E" + i
                });
            }

            this.DataContext = testData;
        }

        private void xamDataGrid1_ClipboardCopying(object sender, Infragistics.Windows.DataPresenter.Events.ClipboardCopyingEventArgs e)
        {
            if (sender is not XamDataGrid xamDataGrid)
            {
                return;
            }

            var strBuilder = new StringBuilder();

            var selectedCells = xamDataGrid.SelectedItems.Cells;
            var selectedCellCount = selectedCells.Count;

            if (selectedCellCount > 0)
            {
                for (var i = 0; i < selectedCellCount; i++)
                {
                    var currentCell = selectedCells[i];

                    if (i > 0)
                    {
                        var previousCell = selectedCells[i - 1];

                        if (previousCell.Record.Index != currentCell.Record.Index)
                        {
                            strBuilder.Append("\r\n");
                        }
                        else
                        {
                            strBuilder.Append('\t');
                        }
                    }

                    strBuilder.Append(currentCell.Value);
                }
            }
            else
            {
                foreach (DataRecord rec in xamDataGrid.SelectedItems.Records)
                {
                    var cells = rec.Cells;
                    var cellCount = cells.Count;

                    for (var i = 0; i < cellCount; i++)
                    {
                        if (i > 0)
                        {
                            strBuilder.Append('\t');
                        }

                        strBuilder.Append(cells[i].Value);
                    }

                    strBuilder.Append("\r\n");
                }
            }

            Clipboard.SetText(strBuilder.ToString());
            e.Cancel = true;
        }

        private void xamDataGrid1_ClipboardPasting(object sender, Infragistics.Windows.DataPresenter.Events.ClipboardPastingEventArgs e)
        {
            if (sender is not XamDataGrid xamDataGrid)
            {
                return;
            }

            e.Cancel = true;

            var activeCell = xamDataGrid.ActiveCell;

            var startRowIndex = activeCell != null
                ? activeCell.Record.Index
                : xamDataGrid.ActiveRecord?.Index ?? 0;

            var startColIndex = activeCell != null
                ? activeCell.Field.Index
                : 0;

            var records = xamDataGrid.Records;
            var fields = xamDataGrid.FieldLayouts[0].Fields;

            var recordCount = Math.Min(e.RecordCount, records.Count - startRowIndex);
            var fieldCount = Math.Min(e.FieldCount, fields.Count - startColIndex);

            for (var i = 0; i < recordCount; i++)
            {
                if (records[startRowIndex + i] is not DataRecord targetRecord)
                {
                    continue;
                }

                for (var j = 0; j < fieldCount; j++)
                {
                    var targetField = fields[startColIndex + j];
                    var value = e.Values[i, j].Value;

                    targetRecord.SetCellValue(targetField, value);
                }
            }
        }
    }

    public class TestData : INotifyPropertyChanged
    {
        private string? m_AAA;
        public string? AAA
        {
            get { return m_AAA; }
            set
            {
                m_AAA = value;
                NotifyPropertyChanged("AAA");
            }
        }

        private string? m_B1;
        public string? B1
        {
            get { return m_B1; }
            set
            {
                m_B1 = value;
                NotifyPropertyChanged("B1");
            }
        }

        private string? m_B2;
        public string? B2
        {
            get { return m_B2; }
            set
            {
                m_B2 = value;
                NotifyPropertyChanged("B2");
            }
        }

        private string? m_CCC;
        public string? CCC
        {
            get { return m_CCC; }
            set
            {
                m_CCC = value;
                NotifyPropertyChanged("CCC");
            }
        }

        private string? m_D1;
        public string? D1
        {
            get { return m_D1; }
            set
            {
                m_D1 = value;
                NotifyPropertyChanged("D1");
            }
        }

        private string? m_D2;
        public string? D2
        {
            get { return m_D2; }
            set
            {
                m_D2 = value;
                NotifyPropertyChanged("D2");
            }
        }

        private string? m_EEE;
        public string? EEE
        {
            get { return m_EEE; }
            set
            {
                m_EEE = value;
                NotifyPropertyChanged("EEE");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}