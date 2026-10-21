using PSXPackagerGUI.Common;

namespace PSXPackagerGUI.Models
{
    public class MainModel : BaseNotifyModel
    {
        private AppMode _mode;
        private bool _isDirty;
        private BatchModel _batchModel;

        public MainModel()
        {
            _batchModel = new BatchModel();
        }

        public AppMode Mode
        {
            get => _mode;
            set => SetProperty(ref _mode, value);
        }

        public bool IsDirty
        {
            get => _isDirty;
            set => SetProperty(ref _isDirty, value);
        }

        public BatchModel BatchModel
        {
            get => _batchModel;
            set => SetProperty(ref _batchModel, value);
        }
    }
}