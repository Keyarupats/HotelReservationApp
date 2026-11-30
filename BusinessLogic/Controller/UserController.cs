using HotelReservation.BusinessLogic.Repository;
using Model;

namespace HotelReservation.BusinessLogic.Controller
{
    public class UserController
    {
        private readonly UserRepository userRepository;

        public UserController()
        {
            userRepository = new UserRepository();
        }

        public UserModel? Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            UserModel? user = userRepository.AuthenticateUser(username.Trim(), password.Trim());

            if (user != null)
            {
                UserSession.CurrentUsername = user.Username;
                UserSession.CurrentRole = user.Role;
            }

            return user;
        }

        public void Logout()
        {
            UserSession.Clear();
        }
    }
}
