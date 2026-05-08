namespace OrionGate.DBL.Models
{
    public class ListModel
    {
        public ListModel()
        {
        }

        public ListModel(string text, string value)
        {
            Text = text;
            Value = value;
        }

        public string Text { get; set; }
        public string Value { get; set; }
    }
}
