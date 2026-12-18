namespace DeepExtensions.SourceGenerators;

partial class DeepExtensionsGenerator
{
    private void AppendDeepDb(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        sb.AppendLine("     #region Deep Copy");
        sb.Append(
           $$"""
                public const string TableName = "\"Items\"";
                public const string PrimaryKeyWhere = "\"Id\" = @Id";

                public const string InsertColumns = "\"SectionId\", \"ProjectId\", \"Section\", \"ProcessGroup\", \"Name\", \"Owner\", \"TargetStatus\", \"UpdateFrequency\", \"ReviewMethod\", \"PrimaryReviewers\", \"AdditionalReviewers\"";
                public const string SelectColumns = "\"Id\", \"SectionId\", \"ProjectId\", \"Section\", \"ProcessGroup\", \"Name\", \"Owner\", \"TargetStatus\", \"UpdateFrequency\", \"ReviewMethod\", \"PrimaryReviewers\", \"AdditionalReviewers\"";
                public const string InsertParams = "@SectionId, @ProjectId, @Section, @ProcessGroup, @Name, @Owner, @TargetStatus, @UpdateFrequency, @ReviewMethod, @PrimaryReviewers, @AdditionalReviewers";
                public const string SelectParams = "@Id, @SectionId, @ProjectId, @Section, @ProcessGroup, @Name, @Owner, @TargetStatus, @UpdateFrequency, @ReviewMethod, @PrimaryReviewers, @AdditionalReviewers";
                public const string UpdateSet = "\"SectionId\" = @SectionId, \"ProjectId\" = @ProjectId, \"ProcessGroup\" = @ProcessGroup, \"Name\" = @Name, \"Owner\" = @Owner, \"TargetStatus\" = @TargetStatus, \"UpdateFrequency\" = @UpdateFrequency, \"ReviewMethod\" = @ReviewMethod, \"PrimaryReviewers\" = @PrimaryReviewers, \"AdditionalReviewers\" = @AdditionalReviewers";


            """);

        sb.Append(
            $$"""
                        public void BindToCommand(DbCommand command, string parameterPrefix = "@")
                {
                    if (command is null) throw new ArgumentNullException(nameof(command));

                    //command.AddParameter(parameterPrefix + "Id", Id); // auto generated primary kay
                    command.AddParameter(parameterPrefix + "SectionId", SectionId);
                    command.AddParameter(parameterPrefix + "ProjectId", ProjectId);
                    command.AddParameter(parameterPrefix + "Section", Section);
                    command.AddParameter(parameterPrefix + "ProcessGroup", ProcessGroup);
                    command.AddParameter(parameterPrefix + "Name", Name);
                    command.AddParameter(parameterPrefix + "Owner", Owner);
                    command.AddParameter(parameterPrefix + "TargetStatus", TargetStatus);
                    command.AddParameter(parameterPrefix + "UpdateFrequency", UpdateFrequency);
                    command.AddParameter(parameterPrefix + "ReviewMethod", ReviewMethod);
                    command.AddParameter(parameterPrefix + "PrimaryReviewers", PrimaryReviewers);
                    command.AddParameter(parameterPrefix + "AdditionalReviewers", AdditionalReviewers);
                    //command.AddParameter(parameterPrefix + "Key", Key);
                    //command.AddParameter(parameterPrefix + "ProjectGroup", IsProjectGroup ? 1 : 0);
                }

                //private static void AddParameter(DbCommand command, string name, object? value)
                //{
                //    var param = command.CreateParameter();
                //    param.ParameterName = name;
                //    param.Value = value ?? DBNull.Value;
                //    command.Parameters.Add(param);
                //}

                public static ConfigurationItem FromDataRecord(IDataRecord record)
                {
                    if (record is null) throw new ArgumentNullException(nameof(record));

                    var result = new ConfigurationItem();

                    for (int i = 0; i < record.FieldCount; i++)
                    {
                        if (record.IsDBNull(i)) continue;

                        switch (record.GetName(i).ToLowerInvariant())
                        {
                        case "id":
                            result.Id = record.GetInt32(i);
                            break;

                        case "sectionid":
                            result.SectionId = record.GetInt32(i);
                            break;

                        case "projectid":
                            result.ProjectId = record.GetString(i);
                            break;

                        case "section":
                            result.Section = record.GetString(i);
                            break;

                        case "processgroup":
                            result.ProcessGroup = record.GetString(i);
                            break;

                        case "name":
                            result.Name = record.GetString(i);
                            break;

                        case "owner":
                            result.Owner = record.GetString(i);
                            break;

                        case "targetstatus":
                            result.TargetStatus = record.GetString(i);
                            break;

                        case "updatefrequency":
                            result.UpdateFrequency = record.GetString(i);
                            break;

                        case "reviewmethod":
                            result.ReviewMethod = record.GetString(i);
                            break;

                        case "primaryreviewers":
                            result.PrimaryReviewers = record.GetString(i);
                            break;

                        case "additionalreviewers":
                            result.AdditionalReviewers = record.GetString(i);
                            break;
                        }
                    }

                    return result;
                }
            }

            public static class ConfigurationItemExtensions
            {
                public static ConfigurationItem ToConfigurationItem(this IDataRecord record)
                     => ConfigurationItem.FromDataRecord(record);
            }
            """);

        sb.AppendLine("    #endregion");
    }

    private void AppendDeepLdapExtensions(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        sb.Append(
            $$"""
            public static class {{className}}LdapExtensions
            {
                public static {{className}} To{{className}}(this IDataRecord record)
                     => {{className}}.FromDataRecord(record);
            }
            """);
    }
}
