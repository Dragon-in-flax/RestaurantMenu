using RestaurantMenu.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMenu
{
    public partial class FormIngredientManagement : Form
    {
        private IngredientController _ingredientController;

        public FormIngredientManagement()
        {
            InitializeComponent();

            _ingredientController = new IngredientController();

            
            

            RefreshData();
        }
        

        private void RefreshData()
        {
            /*Ingredient selectedIngredient =
                lstIngredients.SelectedItem as Ingredient;

            lstIngredients.DataSource = null;
            lstIngredients.DataSource =
                _ingredientController.GetAllIngredients().ToList();

            lstIngredients.DisplayMember = "Name";

            if (selectedIngredient != null)
            {
                lstIngredients.SelectedItem = selectedIngredient;
            }

            RefreshStockTable();
            RefreshMovementTable();*/
        }

        private void RefreshStockTable()
        {
            var balances = _ingredientController
                .GetAllStockBalances()
                .Select(balance => new
                {
                    Name = balance.Ingredient.Name,
                    OnHand = balance.OnHandQuantityGrams,
                    Reserved = balance.ReservedQuantityGrams,
                    Available = balance.AvailableQuantityGrams
                })
                .ToList();

            dgvStock.DataSource = null;
            dgvStock.DataSource = balances;
        }

        private void RefreshMovementTable()
        {
            var movements = _ingredientController
                .GetAllStockMovements()
                .OrderByDescending(movement => movement.Date)
                .Select(movement => new
                {
                    Date = movement.Date.ToString("dd.MM.yyyy HH:mm:ss"),
                    Ingredient = movement.Ingredient.Name,
                    Type = GetMovementTypeName(movement.Type),
                    Quantity = movement.QuantityGrams,
                    Description = movement.Description
                })
                .ToList();

            //dgvMovements.DataSource = null;
            //dgvMovements.DataSource = movements;
        }

        private string GetMovementTypeName(StockMovementType type)
        {
            switch (type)
            {
                case StockMovementType.Receipt:
                    return "Поступление";

                case StockMovementType.WriteOff:
                    return "Списание";

                case StockMovementType.Consumption:
                    return "Расход";

                default:
                    return "Неизвестная операция";
            }
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtSearchIngredients_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvIngredients_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvIngredients_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteIngredient_Click(object sender, EventArgs e)
        {

        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {

        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {

        }
    }
}
