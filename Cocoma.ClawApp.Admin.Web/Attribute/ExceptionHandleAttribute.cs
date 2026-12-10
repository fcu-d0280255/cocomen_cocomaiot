using System;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Web.Mvc;
using Binodata.Libary.Extensions;
using Binodata.Web.Common.SymmetryEncryption;

namespace Cocoma.ClawApp.Admin.Web.Attribute
{
    class ExceptionHandleAttribute : 
        HandleErrorAttribute, 
        Vistor<DbEntityValidationException, DbUpdateConcurrencyException, DbUpdateException, NotSupportedException, InvalidOperationException, Exception>
    {
        private string errorMessage = string.Empty;

        public override void OnException(ExceptionContext context)
        {
            context.Exception.Accept(this);
            if( !string.IsNullOrEmpty( errorMessage )  )
            {
                context.ExceptionHandled = true;
                var data = new ViewDataDictionary();
                data["ErrorMessage"] = errorMessage;
                context.Result = new ViewResult()
                {
                    ViewName = "Error",
                    ViewData = data
                };
            }
        }

        public void visit(DbEntityValidationException ex)
        {
            string result = string.Empty;
            foreach (var eve in ex.EntityValidationErrors)
            {
                result += "---" + eve.Entry.Entity.GetType().Name;
                foreach (var ve in eve.ValidationErrors)
                {
                    result += "x" + ve.PropertyName;
                    result += "x" + ve.ErrorMessage;
                }
            }
            errorMessage = "error# " + EncryptionTools.barCode.Encrypto(result);
        }

        public void visit(DbUpdateException ex)
        {
            errorMessage = "error# " + EncryptionTools.barCode.Encrypto(ex.Message);
        }

        public void visit(InvalidOperationException ex)
        {
            errorMessage = "error# " + EncryptionTools.barCode.Encrypto(ex.Message);
        }

        public void visit(NotSupportedException ex)
        {
            errorMessage = "error# " + EncryptionTools.barCode.Encrypto(ex.Message);
        }

        public void visit(DbUpdateConcurrencyException ex)
        {
            errorMessage = "error# " + EncryptionTools.barCode.Encrypto(ex.Message);
        }

        public void visit(Exception ex)
        {
            errorMessage = "error# " + EncryptionTools.barCode.Encrypto(ex.Message);
        }
    }
}

