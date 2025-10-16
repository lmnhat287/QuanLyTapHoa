using System;
using System.Collections.Generic;
using System.Text;
using DataLayer;
using TransferObject;
using Microsoft.Data.SqlClient;

namespace BusinessLayer
{
    public class ChangePW_BL
    {
        private readonly ChangePW_DL _changePW_DL = new ChangePW_DL();

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            // Kiểm tra mật khẩu cũ trước
            if (_changePW_DL.CheckOldPassword(username, oldPassword))
            {
                return _changePW_DL.ChangePassword(username, oldPassword, newPassword);
            }
            return false;
        }
    }
}
