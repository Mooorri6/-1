using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestProject4
{
    [TestClass]
    public class Form1Tests
    {

        [TestMethod]
        public void GetPartnerIdByLogin_ValidINN_ReturnsPartnerId()
        {
            var service = new PartnerService();
            string validINN = "1234567890";
            service.AddTestPartner(new Partner { Id = 1, INN = validINN });

            var result = service.GetPartnerIdByLogin(validINN);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Value);
        }

        [TestMethod]
        public void ConfigureButtonVisibility_ManagerRole_ShowsConfirmButton()
        {
            var service = new FormLogic("Менеджер");

            var buttons = service.ConfigureButtonVisibility();

            Assert.IsTrue(buttons.ConfirmButtonVisible);
            Assert.IsFalse(buttons.PayButtonVisible);
            Assert.IsFalse(buttons.SaveButtonVisible);
        }

        [TestMethod]
        public void ValidateProductData_ValidData_ReturnsTrue()
        {
            string article = "TEST001";
            string name = "Test Product";
            string type = "Test Type";

            bool result = ProductValidator.ValidateProductData(article, name, type);

            Assert.IsTrue(result);
        }


        [TestMethod]
        public void GetPartnerIdByLogin_InvalidINN_ReturnsNull()
        {
            var service = new PartnerService();
            string invalidINN = "wrong_inn";

            var result = service.GetPartnerIdByLogin(invalidINN);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void ValidateProductData_EmptyArticle_ReturnsFalse()
        {
            string article = "";
            string name = "Test Product";
            string type = "Test Type";

            bool result = ProductValidator.ValidateProductData(article, name, type);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidateProductData_AllEmptyFields_ReturnsFalse()
        {
            string article = "";
            string name = "";
            string type = "";

            bool result = ProductValidator.ValidateProductData(article, name, type);

            Assert.IsFalse(result);
        }
    }

    public class PartnerService
    {
        private List<Partner> _partners = new List<Partner>();

        public void AddTestPartner(Partner partner)
        {
            _partners.Add(partner);
        }

        public int? GetPartnerIdByLogin(string login)
        {
            try
            {
                var partner = _partners.FirstOrDefault(p => p.INN == login);
                if (partner != null)
                {
                    return partner.Id;
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    public class FormLogic
    {
        private string _userRole;

        public FormLogic(string userRole)
        {
            _userRole = userRole;
        }

        public ButtonVisibility ConfigureButtonVisibility()
        {
            var buttons = new ButtonVisibility();

            if (_userRole == "Менеджер")
            {
                buttons.ConfirmButtonVisible = true;
                buttons.PayButtonVisible = false;
                buttons.SaveButtonVisible = false;
            }
            else if (_userRole == "Партнер")
            {
                buttons.ConfirmButtonVisible = false;
                buttons.PayButtonVisible = true;
                buttons.SaveButtonVisible = true; 
            }

            return buttons;
        }
    }

    public class ProductValidator
    {
        public static bool ValidateProductData(string article, string name, string type)
        {
            if (string.IsNullOrWhiteSpace(article))
                return false;

            if (string.IsNullOrWhiteSpace(name))
                return false;

            if (string.IsNullOrWhiteSpace(type))
                return false;

            return true;
        }
    }

    public class Partner
    {
        public int Id { get; set; }
        public string INN { get; set; }
    }

    public class ButtonVisibility
    {
        public bool ConfirmButtonVisible { get; set; }
        public bool PayButtonVisible { get; set; }
        public bool SaveButtonVisible { get; set; }
    }
}