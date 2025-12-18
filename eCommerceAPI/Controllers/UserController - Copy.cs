//using Microsoft.AspNetCore.Mvc;

//namespace eCommerceAPI.Controllers
//{
//    public class UserController : Controller
//    {
//        private static List<string> users = new List<string>() {"Excellent", "Lucky", "Sipho", "Jane"};

//        [HttpGet]
//        public List<string> Users()
//        {
//            return users;

//        }
//        [HttpGet("{id}")]
//        public string User(int id)
//        {
//            if(id >= 0 && id < users.Count)
//            {
//                return users[id];
//            }
//            return "";
//        }

//        [HttpPost]
//        public void CreateUser(string userName)
//        {
//            users.Add(userName);
    
//        }

//        [HttpPut]
//        public void UpdateUser(int id, string userName)
//        {
//            if(id >=0 && id < users.Count )
//            {
//                users[id] = userName;
//            }
            
//        }

//        [HttpDelete]
//        public void DeleteUser(int id)
//        {
//            if (id >= 0 && id < users.Count)
//            {
//                users.RemoveAt(id);
//            }

//        }


//    }
//}
