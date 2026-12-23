FileItem f = new FileItem("backup.bin", 500);
TextFile txt = new TextFile("notes.txt", 12, "UTF-8");
MediaFile media = new MediaFile("audio.mp3", 4500, 300);
CodeFile code = new CodeFile("Program.cs", 4, "UTF-8", "C#");
ImageFile img = new ImageFile("photo.png", 800, "1920x1080");
VideoFile vid = new VideoFile("video.mp4", 25000, 600, "1080p");

Console.WriteLine(f.GetInfo());
Console.WriteLine($"{txt.GetInfo()} {txt.GetTextInfo()}");
Console.WriteLine($"{media.GetInfo()} {media.GetDurationInfo()}");
Console.WriteLine($"{code.GetInfo()} {code.GetCodeInfo()}");
Console.WriteLine($"{img.GetInfo()} {img.GetImageInfo()}");
Console.WriteLine($"{vid.GetInfo()} {vid.GetVideoInfo()}");

class FileItem {
	private string _name = "";
	public string Name {
		get { return _name; }
		set {
			if (!string.IsNullOrWhiteSpace(value)) {
				_name = value;
			}
		}
	}
	public int SizeKb { get; set; }
	public FileItem(string name, int sizeKb) {
		Name = name;
		SizeKb = sizeKb;
	}
	public string GetInfo() {
		return $"Файл: {Name} ({SizeKb} КБ)";
	}
}

class TextFile : FileItem {
	public string Encoding { get; set; }
	public TextFile(string name, int sizeKb, string encoding) : base(name, sizeKb) {
		Encoding = encoding;
	}
	public string GetTextInfo() {
		return $"Кодировка: {Encoding}";
	}
}

class MediaFile : FileItem {
	public int DurationSec { get; set; }
	public MediaFile(string name, int sizeKb, int durationSec) : base(name, sizeKb) {
		DurationSec = durationSec;
	}
	public string GetDurationInfo() {
		return $"Длительность: {DurationSec} сек";
	}
}

class CodeFile : TextFile {
	public string Language { get; set; }
	public CodeFile(string name, int sizeKb, string encoding, string language) : base(name, sizeKb, encoding) {
		Language = language;
	}
	public string GetCodeInfo() {
		return $"Язык: {Language} ({GetTextInfo()})";
	}
}

class ImageFile : FileItem {
	public string Resolution { get; set; }
	public ImageFile(string name, int sizeKb, string resolution) : base(name, sizeKb) {
		Resolution = resolution;
	}
	public string GetImageInfo() {
		return $"Разрешение: {Resolution}";
	}
}

class VideoFile : MediaFile {
	public string Quality { get; set; }
	public VideoFile(string name, int sizeKb, int durationSec, string quality) : base(name, sizeKb, durationSec) {
		Quality = quality;
	}
	public string GetVideoInfo() {
		return $"Качество: {Quality} ({GetDurationInfo()})";
	}
}

