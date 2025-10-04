using System.Collections;
using System.Globalization;
using System.Reflection;

namespace InexaAuth.Shareds.Binders;
public static class MiniBinder
{
	/// <summary>
	/// Crée et remplit un objet de type T à partir de couples "chemin=valeur"
	/// </summary>
	public static T Bind<T>(params string[] data) where T : new()
	{
		var obj = new T();

		foreach (var line in data)
		{
			var parts = line.Split('=', 2);
			if (parts.Length != 2) continue;

			string chemin = parts[0].Trim();
			string valeur = parts[1].Trim();

			SetValue(obj, chemin, valeur);
		}

		return obj;
	}

	private static void SetValue(object target, string chemin, string valeur)
	{
		var segments = chemin.Split('.');
		object current = target;
		Type type = target.GetType();

		for (int i = 0; i < segments.Length; i++)
		{
			string segment = segments[i];
			string? dictKey = null;
			int? index = null;

			// Gestion des listes/dictionnaires : segment[clé]
			if (segment.Contains("["))
			{
				var name = segment.Substring(0, segment.IndexOf("["));
				var key = segment.Substring(segment.IndexOf("[") + 1).TrimEnd(']');

				var prop = type.GetProperty(name, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
				if (prop == null) return;

				if (typeof(IDictionary).IsAssignableFrom(prop.PropertyType))
					dictKey = key;
				else
					index = int.Parse(key);

				segment = name;
			}

			var property = type.GetProperty(segment, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
			if (property == null) return;

			if (i == segments.Length - 1) // dernière étape
			{
				if (dictKey != null) // dictionnaire
				{
					var dict = property.GetValue(current) as IDictionary;
					if (dict == null)
					{
						dict = (IDictionary)Activator.CreateInstance(property.PropertyType)!;
						property.SetValue(current, dict);
					}

					var valueType = property.PropertyType.GetGenericArguments()[1];

					if (IsSimpleType(valueType))
						dict[dictKey] = ConvertValue(valeur, valueType);
					else
					{
						// Valeur complexe → on crée un objet et on assigne récursivement
						if (!dict.Contains(dictKey))
							dict[dictKey] = Activator.CreateInstance(valueType)!;

						SetValue(dict[dictKey]!, string.Join(".", segments.Skip(i)), valeur);
					}
				}
				else if (index != null) // liste
				{
					var list = property.GetValue(current) as IList;
					if (list == null)
					{
						var listType = typeof(List<>).MakeGenericType(property.PropertyType.GetGenericArguments()[0]);
						list = (IList)Activator.CreateInstance(listType)!;
						property.SetValue(current, list);
					}

					var elementType = property.PropertyType.GetGenericArguments()[0];
					while (list.Count <= index.Value) list.Add(GetDefault(elementType));

					if (IsSimpleType(elementType))
						list[index.Value] = ConvertValue(valeur, elementType);
					else
					{
						SetValue(list[index.Value]!, string.Join(".", segments.Skip(i)), valeur);
					}
				}
				else // propriété simple
				{
					property.SetValue(current, ConvertValue(valeur, property.PropertyType));
				}
			}
			else // descente dans un objet imbriqué
			{
				object? next = property.GetValue(current);
				if (next == null)
				{
					next = Activator.CreateInstance(property.PropertyType);
					property.SetValue(current, next);
				}

				current = next;
				type = current.GetType();
			}
		}
	}

	private static object? ConvertValue(string valeur, Type targetType)
	{
		if (targetType == typeof(string)) return valeur;
		if (targetType == typeof(DateTime)) return DateTime.Parse(valeur, CultureInfo.InvariantCulture);
		if (targetType.IsEnum) return Enum.Parse(targetType, valeur, true);
		if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			if (string.IsNullOrEmpty(valeur)) return null;
			return ConvertValue(valeur, Nullable.GetUnderlyingType(targetType)!);
		}
		return Convert.ChangeType(valeur, targetType, CultureInfo.InvariantCulture);
	}

	private static object? GetDefault(Type t) => t.IsValueType ? Activator.CreateInstance(t) : null;

	private static bool IsSimpleType(Type type)
	{
		return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(DateTime) ||
			   type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
	}
}

