using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BetterAmongUs.Data.Json
{
	// Token: 0x020000DF RID: 223
	
	
	internal sealed class BetterGameSettingsFile : AbstractJsonFile
	{
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001EB1C File Offset: 0x0001CD1C
		internal override string FilePath
		{
			get
			{
				return BetterDataManager.SettingsFile;
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001EB34 File Offset: 0x0001CD34
		protected override bool Load()
		{
			bool flag = base.Load();
			bool flag2 = flag;
			if (flag2)
			{
				foreach (KeyValuePair<int, object> keyValuePair in this.Settings.ToArray<KeyValuePair<int, object>>())
				{
					object obj = keyValuePair.Value;
					bool flag3 = obj is JsonElement;
					if (flag3)
					{
						JsonElement jsonElement = (JsonElement)obj;
						try
						{
							Dictionary<int, object> settings = this.Settings;
							int key = keyValuePair.Key;
							switch (jsonElement.ValueKind)
							{
							case JsonValueKind.String:
								obj = jsonElement.GetString();
								goto IL_138;
							case JsonValueKind.Number:
							{
								int num;
								bool flag4 = jsonElement.TryGetInt32(out num);
								if (flag4)
								{
									obj = num;
									goto IL_138;
								}
								float num2;
								bool flag5 = jsonElement.TryGetSingle(out num2);
								if (flag5)
								{
									obj = num2;
									goto IL_138;
								}
								byte b;
								bool flag6 = jsonElement.TryGetByte(out b);
								if (flag6)
								{
									obj = b;
									goto IL_138;
								}
								break;
							}
							case JsonValueKind.True:
								obj = true;
								goto IL_138;
							case JsonValueKind.False:
								obj = false;
								goto IL_138;
							}
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
							defaultInterpolatedStringHandler.AppendLiteral("Unsupported JSON type: ");
							defaultInterpolatedStringHandler.AppendFormatted<JsonValueKind>(jsonElement.ValueKind);
							throw new NotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
							IL_138:
							settings[key] = obj;
						}
						catch (System.Exception ex)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 2);
							defaultInterpolatedStringHandler2.AppendLiteral("Failed to convert JSON element for key ");
							defaultInterpolatedStringHandler2.AppendFormatted<int>(keyValuePair.Key);
							defaultInterpolatedStringHandler2.AppendLiteral(": ");
							defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
							Logger.Error(defaultInterpolatedStringHandler2.ToStringAndClear(), "Error", false, true);
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001ED0C File Offset: 0x0001CF0C
		protected override void WriteToFile(string json)
		{
			JsonElement property = JsonDocument.Parse(json, default(JsonDocumentOptions)).RootElement.GetProperty("Settings");
			StringBuilder stringBuilder = new StringBuilder();
			foreach (JsonProperty jsonProperty in property.EnumerateObject())
			{
				bool flag = stringBuilder.Length > 0;
				if (flag)
				{
					stringBuilder.Append('|');
				}
				stringBuilder.Append(jsonProperty.Name).Append('/').Append(jsonProperty.Value.GetRawText());
			}
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
				{
					gzipStream.Write(bytes, 0, bytes.Length);
				}
				memoryStream.Position = 0L;
				File.WriteAllText(this.FilePath, Convert.ToBase64String(memoryStream.ToArray()));
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001EE60 File Offset: 0x0001D060
		protected override string ReadFromFile()
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(File.ReadAllText(this.FilePath).Trim())))
			{
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
				{
					using (StreamReader streamReader = new StreamReader(gzipStream))
					{
						string text = streamReader.ReadToEnd();
						Dictionary<string, JsonElement> dictionary = new Dictionary<string, JsonElement>();
						string[] array = text.Split('|', StringSplitOptions.RemoveEmptyEntries);
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split('/', 2, StringSplitOptions.None);
							bool flag = array2.Length == 2;
							if (flag)
							{
								using (JsonDocument jsonDocument = JsonDocument.Parse(array2[1], default(JsonDocumentOptions)))
								{
									dictionary[array2[0]] = jsonDocument.RootElement.Clone();
								}
							}
						}
						Dictionary<int, object> dictionary2 = new Dictionary<int, object>();
						foreach (KeyValuePair<string, JsonElement> keyValuePair in dictionary)
						{
							int key;
							bool flag2 = int.TryParse(keyValuePair.Key, out key);
							if (flag2)
							{
								dictionary2[key] = keyValuePair.Value.Deserialize(typeof(object), (JsonSerializerOptions)null);
							}
						}
						result = JsonSerializer.Serialize(new
						{
							Settings = dictionary2
						}, (JsonSerializerOptions)null);
					}
				}
			}
			return result;
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0001F054 File Offset: 0x0001D254
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x0001F05C File Offset: 0x0001D25C
		[JsonPropertyName("Settings")]
		public Dictionary<int, object> Settings { get; set; } = new Dictionary<int, object>();
	}
}
