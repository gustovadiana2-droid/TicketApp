using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketApp
{
		public static class CurrentUser
		{
			public static string Login { get; set; }
			public static string Role { get; set; }
			public static string FullName { get; set; }

		public static string ConnStr { get; set; } = "server=localhost;port=3306;database=ticket_operator_db;user=root;password=3927;charset=utf8mb4;";
	}
}
