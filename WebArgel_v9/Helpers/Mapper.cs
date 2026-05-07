public static class Mapper
{
    public static List<T> TrimFields<T>(List<T> entities)
    {
        foreach (var entity in entities)
        {
            TrimEntityFields(entity);
        }
        return entities;
    }

    private static void TrimEntityFields<T>(T entity)
    {
        var properties = typeof(T).GetProperties();

        foreach (var property in properties)
        {
            if (property.PropertyType == typeof(string))
            {
                var value = property.GetValue(entity) as string;
                if (value != null)
                {
                    property.SetValue(entity, value.Trim());
                }
            }
        }
    }
}