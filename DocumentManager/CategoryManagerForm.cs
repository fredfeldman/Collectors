namespace DocumentManager
{
    public partial class CategoryManagerForm : Form
    {
        private DocumentContext _context;
        private List<Category> _categories;
        private Category? _selectedCategory;

        public CategoryManagerForm()
        {
            InitializeComponent();
            _context = new DocumentContext();
            _categories = new List<Category>();
        }

        private async void CategoryManagerForm_Load(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                _categories = await Task.Run(() =>
                    _context.Categories
                        .OrderBy(c => c.SortOrder)
                        .ThenBy(c => c.Name)
                        .ToList()
                );

                RefreshCategoryList();
                UpdateStatusLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCategoryList()
        {
            listBoxCategories.Items.Clear();

            foreach (var category in _categories)
            {
                var displayText = category.IsDefault
                    ? $"📌 {category.Name}"
                    : category.Name;
                listBoxCategories.Items.Add(displayText);
            }

            ClearSelection();
        }

        private void listBoxCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxCategories.SelectedIndex >= 0 && listBoxCategories.SelectedIndex < _categories.Count)
            {
                _selectedCategory = _categories[listBoxCategories.SelectedIndex];
                LoadCategoryDetails();
            }
            else
            {
                ClearSelection();
            }
        }

        private void LoadCategoryDetails()
        {
            if (_selectedCategory == null) return;

            txtCategoryName.Text = _selectedCategory.Name;
            txtDescription.Text = _selectedCategory.Description;
            panelColorPreview.BackColor = string.IsNullOrWhiteSpace(_selectedCategory.Color)
                ? Color.White
                : ColorTranslator.FromHtml(_selectedCategory.Color);
            numSortOrder.Value = _selectedCategory.SortOrder;
            chkIsDefault.Checked = _selectedCategory.IsDefault;

            btnEdit.Enabled = true;
            btnDelete.Enabled = !_selectedCategory.IsDefault; // Can't delete default categories
            btnMoveUp.Enabled = listBoxCategories.SelectedIndex > 0;
            btnMoveDown.Enabled = listBoxCategories.SelectedIndex < listBoxCategories.Items.Count - 1;
        }

        private void ClearSelection()
        {
            _selectedCategory = null;
            txtCategoryName.Clear();
            txtDescription.Clear();
            panelColorPreview.BackColor = Color.White;
            numSortOrder.Value = 0;
            chkIsDefault.Checked = false;

            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnMoveUp.Enabled = false;
            btnMoveDown.Enabled = false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtCategoryName.Clear();
            txtDescription.Clear();
            panelColorPreview.BackColor = Color.White;
            numSortOrder.Value = _categories.Count > 0 ? _categories.Max(c => c.SortOrder) + 1 : 1;
            chkIsDefault.Checked = false;

            listBoxCategories.ClearSelected();
            _selectedCategory = null;

            txtCategoryName.Focus();
            btnSave.Enabled = true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Please enter a category name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            try
            {
                var categoryName = txtCategoryName.Text.Trim();

                // Check for duplicate name
                var existingCategory = _categories.FirstOrDefault(c =>
                    c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase) &&
                    c.Id != (_selectedCategory?.Id ?? 0));

                if (existingCategory != null)
                {
                    MessageBox.Show($"A category named '{categoryName}' already exists.",
                        "Duplicate Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Category category;

                if (_selectedCategory == null)
                {
                    // New category
                    category = new Category
                    {
                        Name = categoryName,
                        Description = txtDescription.Text.Trim(),
                        Color = ColorTranslator.ToHtml(panelColorPreview.BackColor),
                        SortOrder = (int)numSortOrder.Value,
                        IsDefault = chkIsDefault.Checked,
                        DateCreated = DateTime.Now
                    };

                    await Task.Run(() =>
                    {
                        _context.Categories.Add(category);
                        _context.SaveChanges();
                    });

                    MessageBox.Show($"Category '{categoryName}' created successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Edit existing category
                    _selectedCategory.Name = categoryName;
                    _selectedCategory.Description = txtDescription.Text.Trim();
                    _selectedCategory.Color = ColorTranslator.ToHtml(panelColorPreview.BackColor);
                    _selectedCategory.SortOrder = (int)numSortOrder.Value;
                    _selectedCategory.IsDefault = chkIsDefault.Checked;

                    await Task.Run(() => _context.SaveChanges());

                    MessageBox.Show($"Category '{categoryName}' updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving category: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedCategory != null)
            {
                btnSave.Enabled = true;
                txtCategoryName.Focus();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCategory == null) return;

            if (_selectedCategory.IsDefault)
            {
                MessageBox.Show("Cannot delete default categories.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if category is in use
            var documentsUsingCategory = _context.Documents
                .Count(d => d.Category == _selectedCategory.Name);

            if (documentsUsingCategory > 0)
            {
                var result = MessageBox.Show(
                    $"This category is used by {documentsUsingCategory} document(s).\n\n" +
                    "Deleting this category will set those documents to 'Uncategorized'.\n\n" +
                    "Are you sure you want to continue?",
                    "Category In Use",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                // Update documents to Uncategorized
                await Task.Run(() =>
                {
                    var docs = _context.Documents
                        .Where(d => d.Category == _selectedCategory.Name)
                        .ToList();

                    foreach (var doc in docs)
                    {
                        doc.Category = "Uncategorized";
                    }

                    _context.SaveChanges();
                });
            }

            var categoryName = _selectedCategory.Name;

            try
            {
                await Task.Run(() =>
                {
                    _context.Categories.Remove(_selectedCategory);
                    _context.SaveChanges();
                });

                MessageBox.Show($"Category '{categoryName}' deleted successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting category: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChooseColor_Click(object sender, EventArgs e)
        {
            using var colorDialog = new ColorDialog
            {
                Color = panelColorPreview.BackColor,
                FullOpen = true
            };

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                panelColorPreview.BackColor = colorDialog.Color;
            }
        }

        private async void btnMoveUp_Click(object sender, EventArgs e)
        {
            if (_selectedCategory == null || listBoxCategories.SelectedIndex <= 0) return;

            var currentIndex = listBoxCategories.SelectedIndex;
            var aboveCategory = _categories[currentIndex - 1];

            // Swap sort orders
            var tempOrder = _selectedCategory.SortOrder;
            _selectedCategory.SortOrder = aboveCategory.SortOrder;
            aboveCategory.SortOrder = tempOrder;

            await Task.Run(() => _context.SaveChanges());
            await LoadCategoriesAsync();

            listBoxCategories.SelectedIndex = currentIndex - 1;
        }

        private async void btnMoveDown_Click(object sender, EventArgs e)
        {
            if (_selectedCategory == null || listBoxCategories.SelectedIndex >= listBoxCategories.Items.Count - 1) return;

            var currentIndex = listBoxCategories.SelectedIndex;
            var belowCategory = _categories[currentIndex + 1];

            // Swap sort orders
            var tempOrder = _selectedCategory.SortOrder;
            _selectedCategory.SortOrder = belowCategory.SortOrder;
            belowCategory.SortOrder = tempOrder;

            await Task.Run(() => _context.SaveChanges());
            await LoadCategoriesAsync();

            listBoxCategories.SelectedIndex = currentIndex + 1;
        }

        private async void btnImportDefaults_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "This will import all default categories that don't already exist.\n\n" +
                "Existing categories will not be affected.\n\n" +
                "Continue?",
                "Import Default Categories",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                var existingNames = _categories.Select(c => c.Name.ToLower()).ToHashSet();
                var imported = 0;
                var maxSortOrder = _categories.Count > 0 ? _categories.Max(c => c.SortOrder) : 0;

                await Task.Run(() =>
                {
                    foreach (var defaultCategory in DefaultCategories.GetAll())
                    {
                        if (!existingNames.Contains(defaultCategory.ToLower()))
                        {
                            _context.Categories.Add(new Category
                            {
                                Name = defaultCategory,
                                Description = $"Default category: {defaultCategory}",
                                Color = "#FFFFFF",
                                SortOrder = ++maxSortOrder,
                                IsDefault = true,
                                DateCreated = DateTime.Now
                            });
                            imported++;
                        }
                    }

                    if (imported > 0)
                    {
                        _context.SaveChanges();
                    }
                });

                MessageBox.Show($"Imported {imported} default categories.",
                    "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error importing default categories: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void UpdateStatusLabel()
        {
            lblStatus.Text = $"Total Categories: {_categories.Count} (Custom: {_categories.Count(c => !c.IsDefault)}, Default: {_categories.Count(c => c.IsDefault)})";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _context?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
