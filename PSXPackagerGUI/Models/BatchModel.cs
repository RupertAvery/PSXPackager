using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using PSXPackagerGUI.Common;

namespace PSXPackagerGUI.Models
{
    public class BatchModel : BaseNotifyModel
    {
        private ObservableCollection<BatchEntryModel> _batchEntries;
        private ICommand _browseInputCommand;
        private ICommand _browseOutputCommand;
        private ICommand _scanCommand;
        private ICommand _processCommand;
        private bool _isScanning;
        private bool _isProcessing;
        private string _status;
        private double _progress;
        private double _maxProgress;

        private bool _convertImageToPbp;
        private bool _convertPbpToImage;
        private bool _generateResourceFolders;
        private bool _extractResources;
        private bool? _selectAll;
        private bool _isM3U;
        
        private bool _canCreateCue;
        private bool _canCreateM3U;
        private bool _canDeleteCue;
        private bool _canDeleteM3U;

        private ICommand _createCue;
        private ICommand _deleteCue;
        private ICommand _deleteM3U;
        private ICommand _createM3U;

        private ObservableCollection<BatchEntryModel> _selectedItems;
        private bool _pspMode;
        private bool _includeKeysBin;
        private int _processThreads;
        private ObservableCollection<int> _processThreadsList;
        private string _filenameFormat;

        public BatchModel()
        {
            BatchEntries = new ObservableCollection<BatchEntryModel>()
            {
                new BatchEntryModel() { RelativePath = "Final Fantasy VII - Disc 1.bin", MaxProgress = 100, Progress = 50, Status = "Writing (50%)..."}
            };
            _selectedItems = new ObservableCollection<BatchEntryModel>();
            _processThreads = 1;
            _processThreadsList = new ObservableCollection<int>() { 1, 2, 3, 4 };
            PropertyChanged += OnPropertyChanged;
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BatchModel.SelectAll))
            {
                if (SelectAll.HasValue)
                {
                    if (SelectAll.Value)
                    {
                        foreach (var entry in BatchEntries)
                        {
                            entry.IsSelected = true;
                        }
                    }
                    else
                    {
                        foreach (var entry in BatchEntries)
                        {
                            entry.IsSelected = false;
                        }
                    }
                }
            }

            else if (e.PropertyName is nameof(BatchModel.ConvertImageToPbp)
                     or nameof(BatchModel.ConvertPbpToImage)
                     or nameof(BatchModel.GenerateResourceFolders)
                     or nameof(BatchModel.ExtractResources))
            {
                foreach (var entry in BatchEntries)
                {
                    entry.Status = "Ready";
                    entry.Progress = 0;
                    entry.HasError = false;
                    entry.MaxProgress = 100;
                    entry.ErrorMessage = null;
                }
            }
        }

        public ObservableCollection<BatchEntryModel> BatchEntries
        {
            get => _batchEntries;
            set => SetProperty(ref _batchEntries, value);
        }

        public ICommand BrowseInputCommand
        {
            get => _browseInputCommand;
            set => SetProperty(ref _browseInputCommand, value);
        }

        public ICommand BrowseOutputCommand
        {
            get => _browseOutputCommand;
            set => SetProperty(ref _browseOutputCommand, value);
        }

        public ICommand ScanCommand
        {
            get => _scanCommand;
            set => SetProperty(ref _scanCommand, value);
        }

        public ICommand ProcessCommand
        {
            get => _processCommand;
            set => SetProperty(ref _processCommand, value);
        }

        public bool IsM3U
        {
            get => _isM3U;
            set => SetProperty(ref _isM3U, value);
        }

        public ObservableCollection<BatchEntryModel> SelectedItems
        {
            get => _selectedItems;
            set => SetProperty(ref _selectedItems, value);
        }


        public ICommand CreateM3U
        {
            get => _createM3U;
            set => SetProperty(ref _createM3U, value);
        }

        public ICommand DeleteM3U
        {
            get => _deleteM3U;
            set => SetProperty(ref _deleteM3U, value);
        }

        public bool CanCreateM3U
        {
            get => _canCreateM3U;
            set => SetProperty(ref _canCreateM3U, value);
        }

        public bool CanDeleteM3U
        {
            get => _canDeleteM3U;
            set => SetProperty(ref _canDeleteM3U, value);
        }

        public ICommand CreateCUE
        {
            get => _createCue;
            set => SetProperty(ref _createCue, value);
        }

        public ICommand DeleteCUE
        {
            get => _deleteCue;
            set => SetProperty(ref _deleteCue, value);
        }
        public bool CanCreateCUE
        {
            get => _canCreateCue;
            set => SetProperty(ref _canCreateCue, value);
        }
        public bool CanDeleteCUE
        {
            get => _canDeleteCue;
            set => SetProperty(ref _canDeleteCue, value);
        }

        public bool IsScanning
        {
            get => _isScanning;
            set
            {
                SetProperty(ref _isScanning, value);
                OnPropertyChanged(nameof(IsBusy));
            }
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                SetProperty(ref _isProcessing, value);
                OnPropertyChanged(nameof(IsBusy));
            }
        }

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public double Progress
        {
            get => _progress;
            set => SetProperty(ref _progress, value);
        }

        public double MaxProgress
        {
            get => _maxProgress;
            set => SetProperty(ref _maxProgress, value);
        }

        public bool ConvertImageToPbp
        {
            get => _convertImageToPbp;
            set => SetProperty(ref _convertImageToPbp, value);
        }

        public bool PSPMode
        {
            get => _pspMode;
            set => SetProperty(ref _pspMode, value);
        }

        public bool IncludeKeysBin
        {
            get => _includeKeysBin;
            set => SetProperty(ref _includeKeysBin, value);
        }

        public bool ConvertPbpToImage
        {
            get => _convertPbpToImage;
            set => SetProperty(ref _convertPbpToImage, value);
        }


        public bool GenerateResourceFolders
        {
            get => _generateResourceFolders;
            set => SetProperty(ref _generateResourceFolders, value);
        }

        public bool ExtractResources
        {
            get => _extractResources;
            set => SetProperty(ref _extractResources, value);
        }

        public int ProcessThreads
        {
            get => _processThreads;
            set => SetProperty(ref _processThreads, value);
        }

        public ObservableCollection<int> ProcessThreadsList
        {
            get => _processThreadsList;
            set => SetProperty(ref _processThreadsList, value);
        }

        public BatchSettingsModel Settings { get; set; }

        public bool IsBusy => IsProcessing || IsScanning;

        public bool? SelectAll
        {
            get => _selectAll;
            set => SetProperty(ref _selectAll, value);
        }

        public string FilenameFormat
        {
            get => _filenameFormat;
            set
            {
                SetProperty(ref _filenameFormat, value);
                OnPropertyChanged(nameof(SampleFilename));
            }
        }

        public string SampleFilename => Popstation.Popstation.GetFilename(FilenameFormat,
                    "Final Fantasy VII - Disc 2.bin",
                    "SCUS94164",
                    "SCUS94163",
                    "Final Fantasy VII - Disc 2",
                    "Final Fantasy VII",
                    "NTSC") + ".pbp";
    }    
}