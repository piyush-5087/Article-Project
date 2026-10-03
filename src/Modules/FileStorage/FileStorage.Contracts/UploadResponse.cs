using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace FileStorage.Contracts;

public record UploadResponse(string FilePath, string FileName, long FileSize, string FileId);
