namespace Cirreum.ExpressionBuilder.Resources;

using Cirreum.ExpressionBuilder.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Resources;

/// <summary>
/// Collection of <see cref="Property" />.
/// </summary>
public class PropertyCollection : IPropertyCollection {

	/// <summary>
	/// Type from which the properties are loaded.
	/// </summary>
	public Type Type { get; private set; }

	/// <summary>
	/// ResourceManager which the properties descriptions should be read from.
	/// </summary>
	public ResourceManager? ResourceManager { get; private set; }

	private readonly HashSet<Type> _visitedTypes;

	private List<Property> Properties { get; set; }

	/// <summary>
	/// Gets the number of <see cref="Property" /> contained in the <see cref="PropertyCollection" />.
	/// </summary>
	public int Count { get { return this.Properties.Count; } }

	/// <summary>
	///
	/// </summary>
	public object SyncRoot { get { throw new NotImplementedException(); } }

	/// <summary>
	///
	/// </summary>
	public bool IsSynchronized { get { throw new NotImplementedException(); } }

	/// <summary>
	/// Retrieves a property based on its Id.
	/// </summary>
	/// <param name="propertyId">Property conventionalized <see cref="Property.Id" />.</param>
	/// <returns></returns>
	public Property? this[string propertyId] {
		get {
			return this.Properties.FirstOrDefault(p => p.Id.Equals(propertyId)) ?? this.FindByPath(propertyId);
		}
	}

	/// <summary>
	/// Instantiates a new <see cref="PropertyCollection" />.
	/// </summary>
	/// <param name="type"></param>
	public PropertyCollection(Type type) {
		this.Type = type;
		this._visitedTypes = [];
		this.Properties = this.LoadProperties(this.Type);
	}

	/// <summary>
	/// Instantiates a new <see cref="PropertyCollection" />.
	/// </summary>
	/// <param name="type"></param>
	/// <param name="resourceManager"></param>
	public PropertyCollection(Type type, ResourceManager resourceManager) : this(type) {
		this.LoadProperties(resourceManager);
	}

	/// <summary>
	/// Loads the properties names from the specified ResourceManager.
	/// </summary>
	/// <param name="resourceManager"></param>
	/// <returns></returns>
	public List<Property> LoadProperties(ResourceManager resourceManager) {
		this.ResourceManager = resourceManager;
		foreach (var property in this.Properties) {
			property.Name = resourceManager.GetString(GetPropertyResourceName(property.Id)) ?? property.Name;
		}

		return this.Properties;
	}

	// Each type is listed only once, which keeps a type that contains itself finite. Follow the path for the rest.
	private Property? FindByPath(string propertyId) {

		MemberInfo? member = null;
		var type = this.Type;

		foreach (var name in propertyId.Split('.')) {
			if (member is not null && IsValue(type)) {
				return null;
			}
			const BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.Instance;
			member = type.GetMember(name, MemberTypes.Property | MemberTypes.Field, bindingFlags).FirstOrDefault();
			if (member is null) {
				return null;
			}
			type = GetMemberType(member);
		}

		if (member is null || !IsValue(type)) {
			return null;
		}

		return new Property(
			propertyId,
			this.ResourceManager?.GetString(GetPropertyResourceName(propertyId)) ?? member.Name,
			member);
	}

	private static bool IsValue(Type type) => type.IsValueType || type == typeof(string);

	private static string GetPropertyResourceName(string propertyConventionName) {
		return propertyConventionName
									.Replace("[", "_")
									.Replace("]", "_")
									.Replace(".", "_");
	}

	private List<Property> LoadProperties(Type type) {

		var list = new List<Property>();

		if (this._visitedTypes.Contains(type)) {
			return list;
		}
		this._visitedTypes.Add(type);

		const BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.Instance;
		var members = type
			.GetFields(bindingFlags)
			.Cast<MemberInfo>()
			.Concat(type.GetProperties(bindingFlags))
			.ToArray();

		foreach (var member in members) {
			list.AddRange(this.GetProperties(member));
		}

		return list;

	}

	private IEnumerable<Property> GetProperties(MemberInfo member) {

		var memberType = GetMemberType(member);

		if (IsValue(memberType)) {
			return [
				new Property(member.Name, member.Name, member)
			];
		}

		if (memberType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(memberType)) {
			return this.LoadProperties(memberType.GetGenericArguments()[0])
					.Select(p => new Property(member.Name + "[" + p.Id + "]", p.Name, p.Info));
		}

		return this.LoadProperties(memberType)
				.Select(p => new Property(member.Name + "." + p.Id, p.Name, p.Info));

	}

	private static Type GetMemberType(MemberInfo member) {
		return member.MemberType == MemberTypes.Property ?
			(member as PropertyInfo)!.PropertyType :
			(member as FieldInfo)!.FieldType;
	}

	/// <summary>
	/// Copies the elements of the <see cref="PropertyCollection" /> to an System.Array,
	/// starting at a particular System.Array index.
	/// </summary>
	/// <param name="array">
	/// The one-dimensional System.Array that is the destination of the elements copied
	/// from System.Collections.ICollection. The System.Array must have zero-based indexing.
	/// </param>
	/// <param name="index">The zero-based index in array at which copying begins.</param>
	public void CopyTo(Array array, int index) {
		this.Properties.CopyTo((Property[])array, index);
	}

	/// <summary>
	/// Returns an enumerator that iterates through a collection.
	/// </summary>
	/// <returns></returns>
	public IEnumerator GetEnumerator() {
		return this.Properties.GetEnumerator();
	}

	/// <summary>
	/// Converts the collection into a list.
	/// </summary>
	/// <returns></returns>
	public IList<Property> ToList() {
		var properties = new Property[this.Properties.Count];
		this.CopyTo(properties, 0);
		return properties;
	}

}