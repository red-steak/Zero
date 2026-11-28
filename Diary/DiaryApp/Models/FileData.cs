using DiaryApp.ViewModels;
using System;
using System.Collections.Generic;

namespace DiaryApp.Models
{
    public class FileData
    {
        public DateTime DateAndTime { get; set; } = DateTime.Now;
        public string FileName { get; set; } = Guid.NewGuid().ToString() + ".day";
        public string Note { get; set; } = string.Empty;
        public WorkKindItem? WorkKind { get; set; }
        public bool Trip { get; set; } = false;
        public string MarkdownContent { get; set; } = string.Empty;
        public bool FreeTimeActivity { get; set; } = false;
        public List<string> Tags { get; set; } = [];
        public Attributes Attributes { get; set; } = new(0, 0, 0, 0, 0, 0, 0, 0);
    }
}
