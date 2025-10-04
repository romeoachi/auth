namespace InexaAuth.Shareds.Apis.Swaggers.Descriptions;

public static class ApiDescriptions
{
	public static class Users
	{
		public const string CreateUserSummary = "Crée un nouvel utilisateur";
		public const string CreateUserDescription = "Permet de créer un utilisateur avec son login, email et rôle.";

		public const string GetUserByIdSummary = "Récupère un utilisateur par Id";
		public const string GetUserByIdDescription = "Retourne l'utilisateur correspondant à l'Id fourni.";

		public const string GetAllUsersSummary = "Liste tous les utilisateurs";
		public const string GetAllUsersDescription = "Retourne la liste des utilisateurs avec des filtres facultatifs.";

		public const string UpdateUserSummary = "Met à jour un utilisateur";
		public const string UpdateUserDescription = "Met à jour les informations d'un utilisateur existant.";

		public const string DeactivateUserSummary = "Désactive un utilisateur";
		public const string DeactivateUserDescription = "Désactive un utilisateur spécifique.";

		public const string SuspendUserSummary = "Suspend un utilisateur";
		public const string SuspendUserDescription = "Suspend un utilisateur spécifique.";
	}
}

