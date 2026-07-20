# Hướng dẫn làm việc nhóm

## Trước khi code

1. Đọc `Docs/PRN222_DeTai_Newsroom.docx`
2. Chạy `Database/FUNewsManagement_Complete.sql`
3. Clone repo, tạo nhánh `feature/...` của mình

## Quy ước commit

```
tv1: thêm cookie authentication
tv2: implement approve/reject news
tv3: thêm dashboard chart
fix: sửa lỗi xóa category còn bài viết
docs: cập nhật README
```

## Checklist trước khi PR

- [ ] `dotnet build` thành công
- [ ] Không commit `bin/`, `obj/`, file user local
- [ ] Đã test smoke chức năng mình phụ trách
- [ ] Cập nhật README nếu đổi cách chạy project
