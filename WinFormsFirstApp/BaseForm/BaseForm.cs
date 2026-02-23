using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public class BaseForm : Form
    {
        protected readonly ILogger Logger;
        protected readonly BindingSource BindingSource = new();
        protected readonly System.Windows.Forms.Timer SearchDebounceTimer;
        protected readonly int PageSize = Config.PageSize;
        protected int CurrentPage = Config.InitialPage;

        public BaseForm() : this(new FileLogger()) { }

        public BaseForm(ILogger logger)
        {
            Logger = logger;
            SearchDebounceTimer = new System.Windows.Forms.Timer { Interval = 300 };
            SearchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            FormClosed += (s, e) =>
            {
                SearchDebounceTimer.Stop();
                SearchDebounceTimer.Dispose();
            };
        }

        private void SearchDebounceTimer_Tick(object? sender, EventArgs e)
        {
            SearchDebounceTimer.Stop();
            ApplyFilters(resetPage: true);
        }

        protected void ExecuteSafe(Action action, string errorTitle)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message, ex);
                MessageBox.Show(this, ex.Message, errorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void OnSearchTextChanged()
        {
            SearchDebounceTimer.Stop();
            SearchDebounceTimer.Start();
        }

        protected void ChangePage(int delta)
        {
            CurrentPage += delta;
            ApplyFilters();
        }

        protected virtual void ApplyFilters(bool resetPage = false) { }
        protected virtual void LoadData() { }

        protected void UpdatePaginationControls(int totalItems, Label pageLabel, Button prevButton, Button nextButton)
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
            CurrentPage = Math.Clamp(CurrentPage, 1, totalPages);

            pageLabel.Text = $"Page {CurrentPage} of {totalPages}";
            prevButton.Enabled = CurrentPage > 1;
            nextButton.Enabled = CurrentPage < totalPages;
        }

        protected List<T> GetPageItems<T>(IEnumerable<T> filteredItems)
        {
            return filteredItems
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();
        }
    }
}
