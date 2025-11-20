namespace mtg.api.Model
{
    public class ScryfallResponse
    {
        public List<ScryfallCard> data { get; set; }
    }
    public class ScryfallCard
    {
        public ImageUris image_uris { get; set; }
    }
    public class ImageUris
    {
        public string small { get; set; }
        public string normal { get; set; }
        public string large { get; set; }
    }
    public class Decks
    {
        public List<string> CardsNames { get; set; }
    }
}
