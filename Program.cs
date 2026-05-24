using PetzThumbnails;

var input = args[0];
var output = args[1];
var size = UInt32.Parse(args[2]);

var stream = new FileStream(input, FileMode.Open, FileAccess.Read);

if (input.EndsWith(".pet"))
{
    var thumb = new PetzThumbnailHandler().GetThumbnailImage(stream, size);
    thumb.Save(output);
}

if (input.EndsWith(".dog") || input.EndsWith(".cat"))
{
    var thumb = Helper.GetBreedThumbnailImage(stream, size);
    thumb.Save(output);
}

if (input.EndsWith(".toy"))
{
    byte[] data = new byte[stream.Length];
    stream.Read(data, 0, data.Length);
    stream.Close();
    var thumb = Helper.GetThumbnail(data, "toy", size);
    thumb.Save(output);
}

if (input.EndsWith(".clo"))
{
    byte[] data = new byte[stream.Length];
    stream.Read(data, 0, data.Length);
    stream.Close();
    var thumb = Helper.GetThumbnail(data, "clo", size);
    thumb.Save(output);
}