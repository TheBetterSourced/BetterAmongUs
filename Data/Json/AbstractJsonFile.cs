using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BetterAmongUs.Data.Json
{
	// Token: 0x020000DD RID: 221
	
	
	internal abstract class AbstractJsonFile
	{
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000512 RID: 1298
		internal abstract string FilePath { get; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001E2D3 File Offset: 0x0001C4D3
		protected virtual JsonSerializerOptions SerializerOptions { get; } = new JsonSerializerOptions
		{
			WriteIndented = true,
			IncludeFields = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.Never,
			PropertyNameCaseInsensitive = true
		};

		// Token: 0x06000514 RID: 1300 RVA: 0x0001E2DC File Offset: 0x0001C4DC
		internal virtual void Init()
		{
			bool hasInit = this._hasInit;
			if (!hasInit)
			{
				this._hasInit = true;
				bool flag = !this.CheckFile();
				if (flag)
				{
					this.Save();
				}
				else
				{
					this.Load();
					this.Save();
				}
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001E324 File Offset: 0x0001C524
		protected virtual bool Load()
		{
			bool result;
			try
			{
				string text = this.TryReadFromFile();
				bool flag = string.IsNullOrEmpty(text.Trim());
				if (flag)
				{
					result = false;
				}
				else
				{
					object obj = JsonSerializer.Deserialize(text, base.GetType(), this.SerializerOptions);
					bool flag2 = obj == null;
					if (flag2)
					{
						Logger.Error("Deserialization returned null", "Error", false, true);
						result = false;
					}
					else
					{
						foreach (PropertyInfo propertyInfo in base.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
						{
							bool flag3 = propertyInfo.GetCustomAttribute<JsonPropertyNameAttribute>() != null && propertyInfo.CanWrite;
							if (flag3)
							{
								object value = propertyInfo.GetValue(obj);
								propertyInfo.SetValue(this, value);
							}
						}
						result = true;
					}
				}
			}
			catch (JsonException ex)
			{
				Logger.Error("JSON parsing error: " + ex.Message, "Error", false, true);
				result = false;
			}
			catch (System.Exception ex2)
			{
				Logger.Error("Unexpected error: " + ex2.Message, "Error", false, true);
				result = false;
			}
			return result;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001E45C File Offset: 0x0001C65C
		private string TryReadFromFile()
		{
			string result;
			try
			{
				result = this.ReadFromFile();
			}
			catch
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001E498 File Offset: 0x0001C698
		protected virtual string ReadFromFile()
		{
			return File.ReadAllText(this.FilePath);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001E4B8 File Offset: 0x0001C6B8
		internal virtual bool Save()
		{
			try
			{
				string json = JsonSerializer.Serialize(this, base.GetType(), this.SerializerOptions);
				this.WriteToFile(json);
			}
			catch (System.Exception ex)
			{
				Logger.Error(ex, "Error", false, true);
				return false;
			}
			return true;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001E510 File Offset: 0x0001C710
		protected virtual void WriteToFile(string json)
		{
			File.WriteAllText(this.FilePath, json);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001E520 File Offset: 0x0001C720
		private bool CheckFile()
		{
			string directoryName = Path.GetDirectoryName(this.FilePath);
			bool flag = !string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName);
			if (flag)
			{
				Directory.CreateDirectory(directoryName);
			}
			bool flag2 = !File.Exists(this.FilePath);
			bool result;
			if (flag2)
			{
				result = false;
			}
			else
			{
				string text = this.TryReadFromFile();
				bool flag3 = string.IsNullOrEmpty(text.Trim());
				if (flag3)
				{
					result = false;
				}
				else
				{
					JsonElement jsonElement = JsonSerializer.Deserialize<JsonElement>(text, (JsonSerializerOptions)null);
					bool flag4 = new FileInfo(this.FilePath).Length == 0L;
					if (flag4)
					{
						result = false;
					}
					else
					{
						try
						{
							bool flag5 = (jsonElement.ValueKind == JsonValueKind.Object && !jsonElement.EnumerateObject().Any<JsonProperty>()) || (jsonElement.ValueKind == JsonValueKind.Array && !jsonElement.EnumerateArray().Any<JsonElement>());
							if (flag5)
							{
								return false;
							}
						}
						catch (JsonException)
						{
							return false;
						}
						catch (System.Exception)
						{
							return false;
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x04000188 RID: 392
		private bool _hasInit;
	}
}
