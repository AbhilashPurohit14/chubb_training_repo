interface IFileStorage
{
    void Save(string fileName);
    void Delete(string fileName);
}
class LocalFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine("Saved file: " + fileName);
    }
    public void Delete(string fileName)
    {
        Console.WriteLine("Deleted: " + fileName);
    }
}
class AzureFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine("Saved azure file: " + fileName);
    }
    public void Delete(string fileName)
    {
        Console.WriteLine("Azure Deleted: " + fileName);
    }
}
class AWSFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine("Saved aws file: " + fileName);
    }
    public void Delete(string fileName)
    {
        Console.WriteLine("AWS Deleted: " + fileName);
    }
}
class FileManager
{
    public void Upload(IFileStorage storage, string fileName)
    {
        storage.Save(fileName);
    }

    public void Upload(IFileStorage storage, string[] fileNames)
    {
        foreach(string file in fileNames)
        {
            storage.Save(file);
        }
    }
}