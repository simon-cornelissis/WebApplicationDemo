namespace WebApplicationDemo.DTOs
{
    public record ProductDto(int Id, string Name);

    public record ProductCreateDto (int Id, string Name, decimal Price, bool InStock);

    public record ProductDeleteDto(int Id);

    public record ProductUpdateDto<T>(int Id, T FieldToUpdate);
}
