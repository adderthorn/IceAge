using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IceAge.ViewModels;

interface IContentViewModel
{
    public string Content { get; set; }
    public event PropertyChangedEventHandler PropertyChanged;
}
