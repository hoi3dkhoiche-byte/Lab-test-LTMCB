# Luật cấp số và xếp hàng phòng 1

## 1. Số thứ tự

Mỗi bệnh nhân nhận một số khi đăng ký, dạng `H-007` hoặc `V-008`.

- Chữ **H** là người có hẹn, đăng ký trong khoảng 15 phút trước hoặc sau giờ hẹn.
- Chữ **V** là người vãng lai, gồm cả người có hẹn nhưng đến ngoài khoảng trên.
- Phần số tăng dần theo thứ tự đăng ký trong ngày, dùng chung cho H và V, không trùng.

Số thứ tự không đổi trong suốt lượt khám. Số cho biết ai đăng ký trước, còn thứ tự gọi theo luật ở mục 2.

## 2. Luật gọi vào phòng 1

Phòng 1 có ba hàng con:

| Hàng | Gồm những ai |
|---|---|
| H | Người có hẹn, chờ khám lần đầu |
| V | Người vãng lai, chờ khám lần đầu |
| Q | Người vừa đo thính lực hoặc nội soi xong, quay về phòng 1 |

1. Trong mỗi hàng, ai vào hàng trước được gọi trước.
2. Bác sĩ gọi xoay vòng theo bốn ô: **H, Q, H, V**, rồi lặp lại.
3. Ô nào có hàng trống thì bỏ qua, xét ô kế tiếp.
4. Sau khi gọi một người, lần gọi sau bắt đầu từ ô kế tiếp ô vừa dùng.
5. Đầu ngày, vòng bắt đầu từ ô H thứ nhất.

Người được gọi mà vắng mặt thì xuống cuối hàng con của mình. Vắng lần thứ ba thì lượt khám bị hủy.

Hàng chờ phòng 2, phòng 3 và quầy thuốc gọi theo thứ tự vào hàng.

## 3. Cam kết

Người đang đứng thứ k trong hàng con của mình được gọi chậm nhất ở lượt gọi thứ:

| Hàng | Chậm nhất | k = 1 | k = 2 |
|---|---|---|---|
| H | 2k | 2 | 4 |
| Q | 4k | 4 | 8 |
| V | 4k | 4 | 8 |

Nếu mỗi lần khám kéo dài tối đa T phút thì thời gian chờ tối đa là số lượt trên nhân với T. Với T = 10 phút, người vãng lai đứng đầu hàng V chờ không quá 40 phút, dù có bao nhiêu người có hẹn đến sau.

## 4. Chứng minh

**Không bỏ qua ai.** Vòng có bốn ô và mỗi hàng có ít nhất một ô. Hàng còn người thì ô của nó không bị bỏ qua. Vì vậy cứ bốn lượt gọi liên tiếp, hàng V đang có người được gọi ít nhất một lần. Hàng Q cũng vậy. Hàng H có hai ô cách đều nên được gọi ít nhất một lần trong hai lượt liên tiếp.

**Không chờ quá lâu.** Người đến sau luôn đứng sau trong cùng hàng, nên vị trí k chỉ giảm, không tăng. Mỗi lần hàng của họ được gọi thì k giảm 1. Người thứ k của hàng V hoặc Q vì thế được gọi sau tối đa 4k lượt, của hàng H sau tối đa 2k lượt. Người mới đến ở các hàng khác không làm thay đổi con số này. Ô bị bỏ qua vì hàng trống chỉ khiến họ được gọi sớm hơn.

**Công bằng với người quay lại.** Họ có hàng riêng nên không phải xếp sau những người mới đăng ký trong lúc họ đi đo. Họ chỉ được một trong bốn ô nên không thể chiếm hết lượt của người mới.

## 5. Ví dụ tính tay

Các ví dụ giả sử vòng đang ở ô đầu tiên.

**Ba người có hẹn, ba người vãng lai, đăng ký xen kẽ xong mới gọi:**

| Lượt gọi | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Người được gọi | H1 | H2 | V1 | H3 | V2 | V3 |

**Mười người có hẹn, hai người vãng lai:**

| Lượt gọi | 1 | 2 | 3 | 4 | 5 | 6 | 7 đến 12 |
|---|---|---|---|---|---|---|---|
| Người được gọi | H1 | H2 | V1 | H3 | H4 | V2 | H5 đến H10 |

Hai người vãng lai được gọi ở lượt 3 và 6, trong cam kết là 4 và 8.

**A quay lại phòng 1 khi có năm người có hẹn và năm người vãng lai mới đang chờ:**

| Lượt gọi | 1 | 2 | 3 | 4 |
|---|---|---|---|---|
| Người được gọi | H1 | **A** | H2 | V1 |

A đứng thứ hai.

**Dòng người quay lại liên tục, hai người vãng lai mới đứng chờ, không có ai có hẹn:**

| Lượt gọi | 1 | 2 | 3 | 4 |
|---|---|---|---|---|
| Người được gọi | Q1 | V1 | Q2 | V2 |
