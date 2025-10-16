using System;
using System.Collections.Generic;
using System.Text;
using DataLayer;
using TransferObject;



namespace BusinessLayer
{
    public class LoginBL
    {
        private readonly LoginDL _loginDL = new LoginDL();

        public bool Login(string username, string password)
        {
            return _loginDL.CheckLogin(username, password);
        }
    }
}
