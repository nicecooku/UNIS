using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;

namespace unis.datamodel
{
    /// <summary>
    /// 도면 이미지
    /// </summary>
    public class MapImage
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public int FileSize { get; set; }
        public byte[] FileData { get; set; }
        public int PosX { get; set; }
        public int PosY { get; set; }

        public MapImage()
        {
            PosX = -1;
            PosY = -1;
        }

        public Image FileImage
        {
            get
            {
                if (FileData.Length < 1) return null;

                //byte[] bArrPicture = FileData;
                //int i = 0;
                //byte[] bArrLen = new byte[4];
                //for (i = 0; i < 4; i++)
                //{
                //    bArrLen[i] = bArrPicture[i + 4];
                //}
                //int nLen = BitConverter.ToInt32(bArrLen, 0);
                ////byte[] bimgArr = new byte[up.Picture.Length - 8];
                //byte[] bimgArr = new byte[nLen];

                //for (i = 0; i < bimgArr.Length; i++)
                //{
                //    bimgArr[i] = bArrPicture[i + 8];
                //}
                MemoryStream ms = new MemoryStream(FileData);
                Bitmap nimg = new Bitmap(ms);
                return nimg;

            }
            set
            {
                MemoryStream ms = new MemoryStream();
                value.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                FileData = ms.ToArray();
                FileSize = FileData.Length;
            }
        }

        public MapImage Clone()
        {
            MapImage m = new MapImage();
            m.Code = Code;
            m.Name = Name;
            m.FileName = FileName;
            m.FileSize = FileSize;
            m.FileData = FileData;
            m.PosX = PosX;
            m.PosY = PosY;
            return m;
        }
    }

    public class MapImages
    {
        private List<MapImage> Members = new List<MapImage>();

        public bool Contains(string code)
        {
            foreach (MapImage member in Members)
            {
                if (member.Code == code)
                    return true;
            }
            return false;
        }

        public void Add(MapImage mapimg)
        {
            if (string.IsNullOrEmpty(mapimg.Code))
                return;

            if (!Contains(mapimg.Code))
                Members.Add(mapimg);
        }

        public void Add(string code, string name)
        {
            MapImage member = new MapImage();
            member.Code = code;
            member.Name = name;

            Add(member);
        }

        public void Update(MapImage mapimg)
        {
            Remove(mapimg.Code);
            Add(mapimg);
        }

        public List<MapImage> GetMapImages()
        {
            return Members;
        }

        public MapImage GetMapImage(string code)
        {
            foreach (MapImage member in Members)
            {
                if (member.Code.Trim() == code.Trim())
                    return member;
            }
            return null;
        }

        public int Count
        {
            get { return Members.Count; }
        }

        public bool Remove(string code)
        {
            foreach (MapImage item in Members)
            {
                if (item.Code == code)
                {
                    return Members.Remove(item);
                }
            }
            return false;
        }

        public void Clear()
        {
            Members.Clear();
        }
    }

}
