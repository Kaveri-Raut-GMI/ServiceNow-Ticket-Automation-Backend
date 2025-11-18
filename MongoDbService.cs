using MongoDB.Driver;
using ServiceNow_Ticket_Automation_Backend;

namespace ServiceNow_Ticket_Automation_Backend
{
    public class MongoDbService
    {
        private readonly IMongoCollection<WeatherForecast> _collection;

        public MongoDbService(string connectionString, string dbName, string collectionName)
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(dbName);
            _collection = database.GetCollection<WeatherForecast>(collectionName);
        }

        public List<WeatherForecast> GetAll() =>
            _collection.Find(_ => true).ToList();

        public WeatherForecast? GetById(string id) =>
            _collection.Find(x => x.Id == id).FirstOrDefault();

        public void Create(WeatherForecast forecast) =>
            _collection.InsertOne(forecast);

        public void Update(string id, WeatherForecast forecast) =>
            _collection.ReplaceOne(x => x.Id == id, forecast);

        public void Delete(string id) =>
            _collection.DeleteOne(x => x.Id == id);
    }
}