using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// Collection of MimeType Constants for using to avoid Typos
/// New MimeType can be added here
/// </summary>
public static class MimeTypes
{
    #region Application
    /// <summary>
    /// MimeType for application / Json
    /// </summary>
    public const string ApplicationJson = "application/json";
    /// <summary>
    /// MimeType for application / Xml
    /// </summary>
    public const string ApplicationXml = "application/xml";
    /// <summary>
    /// MimeType for unknown binary files 
    /// </summary>
    public const string ApplicationOctetStream = "application/octet-stream";
    /// <summary>
    /// MimeType for application / PDF
    /// </summary>
    public const string ApplicationPdf = "application/pdf";
    /// <summary>
    /// MimeType for archive files zip, gzip, tar, rar, 7z etc
    /// </summary>
    public const string ApplicationZip = "application/zip";
    public const string ApplicationGzip = "application/gzip";
    public const string ApplicationXGzip = "application/x-gzip";
    public const string ApplicationTar = "application/tar";
    public const string ApplicationXTar = "application/x-tar";
    public const string ApplicationRar = "application/x-rar-compressed";
    public const string Application7Zip = "application/x-7z-compressed";
    public const string ApplicationXZ = "application/x-xz";
    public const string ApplicationBrotli = "application/x-brotli";
    public const string ApplicationLzma = "application/x-lzma";
    public const string ApplicationZstd = "application/zstd";

    /// <summary>
    /// 
    /// </summary>
    public const string ApplicationMsgpack = "application/msgpack";
    public const string ApplicationProtobuf = "application/protobuf";
    public const string ApplicationThrift = "application/vnd.apache.thrift.binary";
    public const string ApplicationAvro = "application/avro";
    public const string ApplicationParquet = "application/parquet";
    public const string ApplicationOgg = "application/ogg";
    public const string ApplicationFlac = "application/x-flac";
    public const string ApplicationWasm = "application/wasm";
    public const string ApplicationXWasm = "application/x-wasm";
    public const string ApplicationWebAssembly = "application/webassembly";
    public const string ApplicationXWebAssembly = "application/x-webassembly";
    public const string ApplicationXhtml = "application/xhtml+xml";
    public const string ApplicationXhtmlXml = "application/xhtml+xml";
    public const string ApplicationXhtmlXhtml = "application/xhtml+xml";
    public const string ApplicationXhtmlHtml = "application/xhtml+xml";
    public const string ApplicationXhtmlXhtmlXml = "application/xhtml+xml";
    public const string ApplicationXhtmlHtmlXml = "application/xhtml+xml";
    public const string ApplicationXhtmlXhtmlHtml = "application/xhtml+xml";
    public const string ApplicationXhtmlHtmlHtml = "application/xhtml+xml";
    public const string ApplicationXhtmlXhtmlHtmlXml = "application/xhtml+xml";
    #endregion

    #region Image
    /// <summary>
    /// Type
    /// </summary>
    public static string ImageBmp => "image/bmp";
    /// <summary>
    /// Type
    /// </summary>
    public static string ImageGif => "image/gif";
    /// <summary>
    /// Type
    /// </summary>
    public static string ImageJpeg => "image/jpeg";
    /// <summary>
    /// Type
    /// </summary>
    public static string ImagePJpeg => "image/pjpeg";
    /// <summary>
    /// Type
    /// </summary>
    public static string ImagePng => "image/png";
    /// <summary>
    /// Type
    /// </summary>
    public static string ImageTiff => "image/tiff";
    /// <summary>
    /// Type
    /// </summary>
    public static string ImageWebp => "image/webp";
    /// <summary>
    /// Type
    /// </summary>
    public static string ImageSvg => "image/svg+xml";
    #endregion

    #region Text/*
    /// <summary>
    /// Type
    /// </summary>
    public static string TextCss => "text/css";
    /// <summary>
    /// Type
    /// </summary>
    public static string TextCsv => "text/csv";
    /// <summary>
    /// Type
    /// </summary>
    public static string TextJavascript => "text/javascript";
    /// <summary>
    /// Type
    /// </summary>
    public static string TextPlain => "text/plain";
    /// <summary>
    /// Type
    /// </summary>
    public static string TextXlsx => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    #endregion
}
