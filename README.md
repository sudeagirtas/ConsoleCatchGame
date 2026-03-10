# Console Catch Game

Bu proje, Console ortamında çalışan bir skor toplama oyunudur.
Oyuncu '@' karakteri ile temsil edilir ve ok tuşları ile hareket eder.
Yukarıdan '*' veya 'O' sembolleri düşer, oyuncu yakaladıkça skor artar.
30 saniye sonunda oyun biter.

## Oyun Kuralları

- Oyuncu ok tuşları ile hareket eder
- Yukarıdan rastgele '*' ve 'O' karakterleri düşer
- Obje yakalandığında skor artar
- Oyun 30 saniye sonunda sona erer

## Log Sistemi

Oyun çalışırken log.txt dosyasına şu olaylar yazılır:

- Tuş basımı → INPUT
- Oyuncu hareketi → MOVE
- Obje oluşumu → itemSpawned
- Obje hareketi → itemMoved
- Çarpışma kontrolü → CHECK
- Skor artışı → COLLISION
- Oyun bitişi → GAME_END

Örnek log satırı:
INPUT -> key=LeftArrow playerX=14 playerY=9
UPDATE -> itemSpawned x=22 y=0
COLLISION -> score=5

## Kullanılan Teknolojiler

- C#
- .NET Console Application
