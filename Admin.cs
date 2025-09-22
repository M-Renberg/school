using System.Reflection.Metadata;

namespace App;

class Admin : IUser
{
    public string Username;
    string _password;
    // public string Name;

    public Admin(string username, string password)
    {
        Username = username;
        _password = password;
        // Name = name;
    }

    public bool TryLogin(string username, string password)
    {
        return username == Username && password == _password;
    }

    public bool IsRole(Role role)
    {
        return Role.Admin == role;
    }

        public Role GetRole()
    {
        return Role.Admin;
    }
}