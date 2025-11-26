using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HvorenkovAO_01_01
{
    public partial class Form1 : Form
    {
        //обьявление полей классов
        private Food baseFood;
        private FatFood foodWithFats;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreateBase_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название продукта!");
                    return;
                }
                //добавление полей в класс
                baseFood = new Food(
                    txtName.Text,
                    double.Parse(txtProtein.Text),
                    double.Parse(txtCarbs.Text)
                );

            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода числовых значений");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        //кнопка добавления
        private void btnShowBase_Click(object sender, EventArgs e)
        {
            if (baseFood != null)
            {
                label2.Text = baseFood.GetInfo();
            }
            else
            {
                MessageBox.Show("Сначала создайте базовый объект");
            }
        }
        //кнопка добавления информации о продукте
        private void btnCreateChild_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName2.Text))
                {
                    MessageBox.Show("Введите название продукта");
                    return;
                }
                //добавление полей
                foodWithFats = new FatFood(
                    txtName2.Text,
                    double.Parse(txtProtein2.Text),
                    double.Parse(txtCarbs2.Text),
                    double.Parse(txtFats.Text)
                );

            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода числовых значений");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        //показ информации
        private void btnShowChild_Click(object sender, EventArgs e)
        {
            if (foodWithFats != null)
            {
                txtChildInfo.Text = foodWithFats.GetInfo();
            }
            else
            {
                MessageBox.Show("Сначала создайте объект с жирам");
            }
        }
    }
}