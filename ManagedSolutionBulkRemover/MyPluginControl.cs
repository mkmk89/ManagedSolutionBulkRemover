using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XrmToolBox.Extensibility;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Sdk;
using McTools.Xrm.Connection;
using System.Activities.Expressions;
using XrmToolBox.Extensibility.Args;
using XrmToolBox.Extensibility.Interfaces;
using System.Net.Http;

namespace ManagedSolutionBulkRemover
{
    public partial class MyPluginControl : PluginControlBase, IStatusBarMessenger, IGitHubPlugin
    {
        private Settings mySettings;
        private List<SolutionItem> solutions = new List<SolutionItem>();
        public event EventHandler<StatusBarMessageEventArgs> SendMessageToStatusBar;


        #region IGitHubPlugin implementation

        public string RepositoryName => "UnmanagedLayerBulkRemover";

        public string UserName => "mkmk89";

        #endregion IGitHubPlugin implementation

        public MyPluginControl()
        {
            InitializeComponent();
            LoadAdBannerAsync();

        }

        private void MyPluginControl_Load(object sender, EventArgs e)
        {
            if (!SettingsManager.Instance.TryLoad(GetType(), out mySettings))
            {
                mySettings = new Settings();

                LogWarning("Settings not found => a new settings file has been created!");
            }
            else
            {
                LogInfo("Settings found and loaded");
            }
        }

        private void tsbGetSolutions_Click(object sender, EventArgs e)
        {
            ExecuteMethod(GetSoltuionsMethod);
        }



        private void GetSoltuionsMethod()
        {
            Logic logic = new Logic(Service);

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Getting solutions",
                Work = (worker, args) =>
                {
                    args.Result = logic.GetSolutions();
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show(args.Error.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    var result = args.Result as EntityCollection;
                    solutions = result.Entities.Select(
                        x => new SolutionItem()
                        {
                            UniqueName = x.Contains("uniquename") ? (string)x.Attributes["uniquename"] : string.Empty,
                            FriendlyName = x.Contains("friendlyname") ? (string)x.Attributes["friendlyname"] : string.Empty,
                            Version = (string)x.Attributes["version"],
                        }).OrderBy(x => x.UniqueName).ToList();
                    ApplyFilter();
                }
            });
        }

        private void RemoveSolutions()
        {
            Logic logic = new Logic(Service);

            managedSolutionsDataGrid.EndEdit();
            List<SolutionItem> selectedRows = solutions.Where(x => x.Selected).ToList();
            if (selectedRows.Count == 0)
            {
                MessageBox.Show("Please select at least one solution");
                return;
            }
            var dialogResult = MessageBox.Show($"Are you sure you want to remove {selectedRows.Count} selected solution(s)?", "Warining", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.Cancel)
                return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Initiating...",
                Work = (worker, args) =>
                {
                    Logger logger = new Logger(this);

                    logic.RemoveSolutions(worker, selectedRows.Select(x => x.UniqueName).ToList(), logger);
                },
                ProgressChanged = e =>
                {
                    // If progress has to be notified to user, use the following method:
                    //SetWorkingMessage("Message to display");
                    SetWorkingMessage(e.UserState.ToString());

                    // If progress has to be notified to user, through the
                    // status bar, use the following method
                    //SendMessageToStatusBar?.Invoke(this, new StatusBarMessageEventArgs(e.ProgressPercentage, e.UserState.ToString()));
                },
                PostWorkCallBack = (args) =>
                {
                    SendMessageToStatusBar?.Invoke(this, new StatusBarMessageEventArgs(string.Empty));

                    if (args.Error != null)
                    {
                        MessageBox.Show(args.Error.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                },
                AsyncArgument = null,
                IsCancelable = true,
                MessageWidth = 340,
                MessageHeight = 150
            });
        }


        /// <summary>
        /// This event occurs when the plugin is closed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MyPluginControl_OnCloseTool(object sender, EventArgs e)
        {
            // Before leaving, save the settings
            SettingsManager.Instance.Save(GetType(), mySettings);
        }

        /// <summary>
        /// This event occurs when the connection has been updated in XrmToolBox
        /// </summary>
        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName, object parameter)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);

            solutions = new List<SolutionItem>();
            ApplyFilter();

            if (mySettings != null && detail != null)
            {
                mySettings.LastUsedOrganizationWebappUrl = detail.WebApplicationUrl;
                LogInfo("Connection has changed to: {0}", detail.WebApplicationUrl);
            }
        }

        internal void AppendText(string text, Color color)
        {
            RichTextBox box = rtbLogs;
            text = text + Environment.NewLine;
            if (InvokeRequired)
            {
                this.Invoke(new Action<string, Color>(AppendText), new object[] { text, color });
                return;
            }
            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;

            box.SelectionColor = color;
            box.AppendText(text);
            box.SelectionColor = box.ForeColor;
        }


        private void tsbDeleteSolutions_Click(object sender, EventArgs e)
        {
            ExecuteMethod(RemoveSolutions);
        }

        private void ApplyFilter()
        {
            string filter = tstbFilter.Text.Trim();

            managedSolutionsDataGrid.EndEdit();
            managedSolutionsDataGrid.DataSource = solutions.Where(
                x => filter.Length == 0
                    || x.UniqueName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0
                    || x.FriendlyName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            SetGridColumns();
            UpdateSelectionCount();
        }

        private void SetGridColumns()
        {
            if (managedSolutionsDataGrid.Columns.Count == 0)
                return;

            foreach (DataGridViewColumn column in managedSolutionsDataGrid.Columns)
                column.ReadOnly = column.Name != nameof(SolutionItem.Selected);

            var selectedColumn = managedSolutionsDataGrid.Columns[nameof(SolutionItem.Selected)];
            selectedColumn.HeaderText = string.Empty;
            selectedColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            selectedColumn.Width = 40;
            selectedColumn.DisplayIndex = 0;

            managedSolutionsDataGrid.Columns[nameof(SolutionItem.UniqueName)].FillWeight = 200;
            managedSolutionsDataGrid.Columns[nameof(SolutionItem.FriendlyName)].FillWeight = 300;
            managedSolutionsDataGrid.Columns[nameof(SolutionItem.Version)].FillWeight = 100;
        }

        private void SetSelected(IEnumerable<SolutionItem> items, bool selected)
        {
            managedSolutionsDataGrid.EndEdit();
            foreach (var item in items)
                item.Selected = selected;
            managedSolutionsDataGrid.Invalidate();
            UpdateSelectionCount();
        }

        private void UpdateSelectionCount()
        {
            lblSelectionCount.Text = $"{solutions.Count(x => x.Selected)} selected of {solutions.Count}";
        }

        private void tstbFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void tsbSelectAll_Click(object sender, EventArgs e)
        {
            SetSelected(managedSolutionsDataGrid.Rows.Cast<DataGridViewRow>().Select(x => (SolutionItem)x.DataBoundItem).ToList(), true);
        }

        private void tsbClearSelection_Click(object sender, EventArgs e)
        {
            SetSelected(solutions, false);
        }

        private void managedSolutionsDataGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (managedSolutionsDataGrid.IsCurrentCellDirty)
                managedSolutionsDataGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void managedSolutionsDataGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            UpdateSelectionCount();
        }

        private async Task LoadAdBannerAsync()
        {
            try
            {
                // Fetch ad details from Google Ad Manager API or your endpoint
                var adDetails = await FetchAdDetailsAsync("http://ads.owware.com/managedsolutionbulkremover");
                if (adDetails != null && !string.IsNullOrEmpty(adDetails.ImageUrl))
                {
                    AddAdBanner(adDetails);
                }
            }
            catch (Exception ex)
            {
                // Handle any errors during ad fetching (e.g., log or show a message)
            }
        }

        private async Task<AdDetails> FetchAdDetailsAsync(string apiUrl)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    // Deserialize response to get ad details (e.g., JSON to AdDetails object)
                    var json = await response.Content.ReadAsStringAsync();
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<AdDetails>(json);
                }
            }
            return null;
        }

        private void AddAdBanner(AdDetails adDetails)
        {
            bannerBox.ImageLocation = adDetails.ImageUrl;
            bannerBox.Visible = true;
            closeBanner.Visible = true;
            closeBanner.Click += (sender, e) => { bannerBox.Visible = false; closeBanner.Visible = false; };
            // Handle click event for ad actions
            bannerBox.Click += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(adDetails.ClickUrl))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = adDetails.ClickUrl,
                        UseShellExecute = true
                    });
                }
            };
        }
    }

    // AdDetails class to deserialize API response
    public class AdDetails
    {
        public string ImageUrl { get; set; }
        public string ClickUrl { get; set; }
    }
}