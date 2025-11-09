using System;
using System.IO;
using System.Windows.Forms;

namespace doan_oop
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            string dataFile = "thuvien.dat";
            ThuVien tv = ThuVien.DocFile(dataFile);

            if (tv.NguoiDungs.Count == 0 && tv.Saches.Count == 0)
            {
                ThuThu admin = new ThuThu("admin", "123", "Người quản lý", "NV001", "Phòng QL");
                tv.ThemNguoiDung(admin);

                DocGia dg1 = new DocGia("user1", "123", "Nguyễn Thành Đạt", "DG001", "0937125489", "MSV001", "Đại học Kinh tế TP.HCM");
                DocGia dg2 = new DocGia("user2", "123", "Ngô Gia Toàn", "DG002", "0978456321", "MSV002", "Đại học Kinh tế TP.HCM");
                DocGia dg3 = new DocGia("user3", "123", "Lại Thành Đạt", "DG003", "0915874632", "MSV003", "Đại học Kinh tế TP.HCM");
                DocGia dg4 = new DocGia("user4", "123", "Mai Đức Phát", "DG004", "0986321475", "MSV004", "Đại học Kinh tế TP.HCM");
                DocGia dg5 = new DocGia("user5", "123", "Vũ Cát Tường", "DG005", "0912345682", "", "");
                DocGia dg6 = new DocGia("user6", "123", "B Ray", "DG006", "0912345683", "", "");
                DocGia dg7 = new DocGia("user7", "123", "Bùi Tường Linh", "DG007", "0912345684", "", "");
                DocGia dg8 = new DocGia("user8", "123", "Ngô Kiến Huy", "DG008", "0912345685", "", "");
                DocGia dg9 = new DocGia("user9", "123", "Hustlang Robber", "DG009", "0912345686", "", "");

                tv.ThemNguoiDung(dg1);
                tv.ThemNguoiDung(dg2);
                tv.ThemNguoiDung(dg3);
                tv.ThemNguoiDung(dg4);
                tv.ThemNguoiDung(dg5);
                tv.ThemNguoiDung(dg6);
                tv.ThemNguoiDung(dg7);
                tv.ThemNguoiDung(dg8);
                tv.ThemNguoiDung(dg9);

                Sach s1 = new Sach("S001", "Đắc Nhân Tâm", "Dale Carnegie", "Kỹ năng sống", 2019, "NXB Trẻ", 10,
                    "Cuốn sách hướng dẫn cách xây dựng các mối quan hệ bền vững, thấu hiểu người khác và phát triển kỹ năng giao tiếp để thành công trong cuộc sống và công việc, đồng thời giúp rèn luyện sự tự tin và nghệ thuật thuyết phục.");

                Sach s2 = new Sach("S002", "Nhà Giả Kim", "Paulo Coelho", "Tiểu thuyết", 2020, "NXB Hội Nhà Văn", 6,
                    "Kể về chàng chăn cừu trên hành trình tìm kho báu cá nhân, khám phá thế giới và bản thân, trải dài từ cánh đồng Tây Ban Nha đến sa mạc đầy thử thách, nơi anh học được giá trị niềm tin, tình yêu và số mệnh, truyền cảm hứng theo đuổi ước mơ.");

                Sach s3 = new Sach("S003", "Tuổi Trẻ Đáng Giá Bao Nhiêu", "Rosie Nguyễn", "Tự truyện", 2018, "NXB Trẻ", 8,
                    "Là lời nhắc nhở về giá trị tuổi trẻ, khích lệ dám mơ, dám hành động và tận hưởng từng khoảnh khắc của cuộc sống, đồng thời học cách đối mặt thất bại, trưởng thành và xây dựng tương lai ý nghĩa.");

                Sach s4 = new Sach("S004", "Rich Dad Poor Dad", "Robert Kiyosaki", "Tài chính", 2017, "NXB Tổng Hợp", 12,
                    "Chia sẻ những bài học về tài chính cá nhân, cách quản lý tiền bạc, đầu tư và tư duy giàu có thông qua câu chuyện so sánh quan điểm khác nhau về tiền và thành công, giúp độc giả phát triển tư duy tài chính thông minh.");

                Sach s5 = new Sach("S005", "Bí Quyết Tay Trắng Thành Triệu Phú", "Napoleon Hill", "Kinh doanh", 2016, "NXB Trẻ", 4,
                    "Cung cấp những nguyên tắc và chiến lược để đạt được sự giàu có và thành công trong kinh doanh, khuyến khích rèn luyện ý chí, tư duy tích cực và kiên trì theo đuổi mục tiêu cá nhân trong mọi lĩnh vực.");

                Sach s6 = new Sach("S006", "Sapiens", "Yuval Noah Harari", "Lịch sử", 2015, "NXB Trẻ", 14,
                    "Là cuộc hành trình qua lịch sử loài người từ thời cổ đại đến hiện đại, khám phá sự tiến hóa, văn hóa, xã hội và các yếu tố hình thành nhân loại, giúp độc giả nhìn nhận lại bản thân, thế giới và mối liên hệ giữa quá khứ và hiện tại.");

                Sach s7 = new Sach("S007", "Atomic Habits", "James Clear", "Kỹ năng sống", 2021, "NXB Alpha", 6,
                    "Hướng dẫn cách hình thành những thói quen tốt, loại bỏ thói quen xấu và tối ưu hóa hành vi cá nhân để đạt hiệu quả cao trong công việc và cuộc sống, với các phương pháp thực tiễn, dễ áp dụng và bền vững.");

                Sach s8 = new Sach("S008", "The Alchemist", "Paulo Coelho", "Tiểu thuyết", 2019, "NXB Hội Nhà Văn", 10,
                    "Kể về hành trình tìm kiếm kho báu và ý nghĩa cuộc sống, nơi nhân vật chính học được cách lắng nghe trái tim, tin vào số mệnh và theo đuổi ước mơ bất chấp thử thách, mang thông điệp về sự kiên trì và tự nhận thức.");

                Sach s9 = new Sach("S009", "Think and Grow Rich", "Napoleon Hill", "Tài chính", 2018, "NXB Trẻ", 8,
                    "Chia sẻ các nguyên tắc tâm lý và chiến lược tư duy để trở nên giàu có, phát triển sự tự tin và quyết tâm, đồng thời truyền cảm hứng hành động có mục tiêu và định hướng rõ ràng trong cuộc sống.");

                Sach s10 = new Sach("S010", "The Power of Habit", "Charles Duhigg", "Kỹ năng sống", 2017, "NXB Alpha", 12,
                    "Phân tích cách thói quen hình thành và ảnh hưởng đến cuộc sống, giúp nhận diện các cơ chế hành vi, thay đổi thói quen xấu và xây dựng thói quen tích cực nhằm nâng cao hiệu quả cá nhân và thành công lâu dài.");

                Sach s11 = new Sach("S011", "Đi Tìm Lẽ Sống", "Viktor Frankl", "Tự truyện", 2016, "NXB Trẻ", 4,
                    "Là câu chuyện về trải nghiệm trong hoàn cảnh khắc nghiệt, khám phá ý nghĩa sống và cách tìm niềm vui, hy vọng trong nghịch cảnh, đồng thời rèn luyện tinh thần kiên cường và sự lạc quan trong cuộc sống.");

                Sach s12 = new Sach("S012", "How to Win Friends & Influence People", "Dale Carnegie", "Kỹ năng sống", 2015, "NXB Trẻ", 10,
                    "Hướng dẫn cách xây dựng các mối quan hệ, thu phục và ảnh hưởng người khác, phát triển kỹ năng giao tiếp và thuyết phục một cách hiệu quả trong đời sống cá nhân và công việc.");

                Sach s13 = new Sach("S013", "1984", "George Orwell", "Tiểu thuyết", 2014, "NXB Hội Nhà Văn", 6,
                    "Vẽ nên bức tranh xã hội tương lai với sự kiểm soát nghiêm ngặt và sự mất tự do cá nhân, khơi gợi suy ngẫm về quyền lực, chính trị và đạo đức, đồng thời cảnh báo những hệ quả từ việc từ bỏ tự do.");

                Sach s14 = new Sach("S014", "The Subtle Art of Not Giving a F*ck", "Mark Manson", "Kỹ năng sống", 2019, "NXB Alpha", 8,
                    "Trình bày cách nhìn nhận và chấp nhận những thất bại, từ bỏ áp lực không cần thiết và tập trung vào những điều thực sự quan trọng trong cuộc sống, giúp độc giả phát triển tư duy thực tế và sự tự chủ.");

                Sach s15 = new Sach("S015", "Người Giàu Có Nhất Thành Babylon", "George S. Clason", "Tài chính", 2017, "NXB Tổng Hợp", 6,
                    "Giải thích những nguyên tắc cơ bản về quản lý tài chính cá nhân, cách tích lũy và đầu tư thông minh, đồng thời rèn luyện tư duy giàu có và thái độ đúng đắn về tiền bạc để xây dựng cuộc sống thịnh vượng.");

                Sach s16 = new Sach("S016", "Fahrenheit 451", "Ray Bradbury", "Tiểu thuyết", 2016, "NXB Hội Nhà Văn", 10,
                    "Miêu tả một thế giới tương lai nơi sách bị cấm và kiến thức bị đốt, qua đó khám phá sức mạnh của tri thức, sự kiểm soát xã hội và giá trị tự do tư tưởng, đồng thời nhấn mạnh tầm quan trọng của văn hóa đọc.");

                Sach s17 = new Sach("S017", "Deep Work", "Cal Newport", "Kỹ năng sống", 2018, "NXB Alpha", 4,
                    "Hướng dẫn cách tập trung sâu vào những công việc quan trọng, loại bỏ những phiền nhiễu xung quanh và nâng cao năng suất cá nhân, đồng thời rèn luyện khả năng chuyên môn và cải thiện hiệu quả học tập, làm việc trong môi trường hiện đại.");

                Sach s18 = new Sach("S018", "Mindset", "Carol Dweck", "Tâm lý", 2019, "NXB Trẻ", 8,
                    "Khám phá cách tư duy, niềm tin và thái độ ảnh hưởng đến thành công, hướng dẫn cách học hỏi từ thất bại, xây dựng sự linh hoạt và tư duy tích cực, giúp phát triển bản thân một cách toàn diện và sẵn sàng đón nhận thử thách.");

                Sach s19 = new Sach("S019", "The Lean Startup", "Eric Ries", "Kinh doanh", 2015, "NXB Tổng Hợp", 6,
                    "Trình bày chiến lược khởi nghiệp tinh gọn, cách thử nghiệm ý tưởng, khai thác tối đa nguồn lực và phát triển doanh nghiệp bền vững, đồng thời cung cấp những bước đi thực tiễn để biến ý tưởng thành thành công thực tế.");

                Sach s20 = new Sach("S020", "Thinking, Fast and Slow", "Daniel Kahneman", "Tâm lý", 2017, "NXB Alpha", 4,
                    "Phân tích hai hệ thống tư duy nhanh và chậm trong con người, giúp nhận thức rõ cách ra quyết định, nhận diện sai lầm, tối ưu hóa logic và trực giác, từ đó nâng cao khả năng đánh giá, lập kế hoạch và định hướng chiến lược trong cuộc sống lẫn công việc.");

                tv.ThemSach(s1);
                tv.ThemSach(s2);
                tv.ThemSach(s3);
                tv.ThemSach(s4);
                tv.ThemSach(s5);
                tv.ThemSach(s6);
                tv.ThemSach(s7);
                tv.ThemSach(s8);
                tv.ThemSach(s9);
                tv.ThemSach(s10);
                tv.ThemSach(s11);
                tv.ThemSach(s12);
                tv.ThemSach(s13);
                tv.ThemSach(s14);
                tv.ThemSach(s15);
                tv.ThemSach(s16);
                tv.ThemSach(s17);
                tv.ThemSach(s18);
                tv.ThemSach(s19);
                tv.ThemSach(s20);

                ThuVien.LuuFile(dataFile, tv);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            FormDangNhap fdn = new FormDangNhap(tv);
            Application.Run(fdn);
            ThuVien.LuuFile(dataFile, tv);
        }
    }
}