namespace EmailClient.Entities;

/// <summary>UID chỉ xác định một thư trong cùng thư mục khi UIDVALIDITY chưa thay đổi.</summary>
public sealed record ImapMessageReference(uint Uid, uint UidValidity);
