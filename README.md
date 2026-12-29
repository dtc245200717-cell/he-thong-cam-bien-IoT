# Đề tài 06 - Hệ thống giám sát cảm biến IoT

## 1. Mô tả đề tài

Xây dựng hệ thống tiếp nhận dữ liệu từ nhiều cảm biến giả lập, lưu trữ dữ liệu và hiển thị trạng thái gần thời gian thực. Khi giá trị vượt ngưỡng cấu hình, hệ thống phát cảnh báo đến client.

Kiến trúc tối thiểu của hệ thống:

```text
Sensor Clients -> Sensor API -> RabbitMQ -> Monitor Worker -> Database
                                      |
                                      +-> Notification Service -> Dashboard Client
```

## 2. Chức năng chính

1. Đăng ký thông tin cảm biến.
2. Tiếp nhận dữ liệu đo từ nhiều cảm biến giả lập.
3. Đưa dữ liệu đo vào hàng đợi để xử lý.
4. Worker lưu và kiểm tra dữ liệu theo ngưỡng cảnh báo.
5. Phát sự kiện khi có giá trị vượt ngưỡng.
6. Gửi cảnh báo realtime đến client giám sát.
7. Tra cứu dữ liệu gần nhất của từng cảm biến.
8. Tra cứu lịch sử dữ liệu theo khoảng thời gian.

## 3. API tối thiểu

```text
POST /sensors
POST /sensors/{id}/readings
GET  /sensors
GET  /sensors/{id}/readings/latest
GET  /sensors/{id}/readings
```

Dữ liệu tối thiểu gồm cảm biến, thời điểm đo, giá trị đo, ngưỡng cảnh báo và trạng thái cảnh báo.
## Tiến độ tuần 4

- Cài đặt và cấu hình RabbitMQ bằng Docker.
- Tích hợp RabbitMQ vào SensorAPI.
- Kết nối SensorSimulator với SensorAPI.
- Giả lập ba cảm biến nhiệt độ và độ ẩm.
- Tự động sinh và gửi dữ liệu cảm biến.
- Xây dựng MonitorWorker tiếp nhận dữ liệu từ hàng đợi RabbitMQ.
- Kiểm thử thành công quá trình truyền nhận dữ liệu giữa các thành phần.

## Kế hoạch tuần 5

- Xây dựng cơ sở dữ liệu.
- Lưu trữ thông tin và lịch sử dữ liệu cảm biến.
- Chuyển chức năng kiểm tra ngưỡng cảnh báo sang MonitorWorker.
- Hoàn thiện API tra cứu dữ liệu.
## Tiến độ tuần 5

- Khởi tạo cơ sở dữ liệu SQLite.
- Xây dựng thư viện IoTData dùng chung.
- Tạo bảng Sensors và Readings.
- Lưu trữ thông tin cảm biến và lịch sử dữ liệu đo.
- Chuyển chức năng kiểm tra ngưỡng cảnh báo sang MonitorWorker.
- Lưu dữ liệu sau khi xử lý từ RabbitMQ.
- Hoàn thiện API tra cứu dữ liệu gần nhất.
- Hoàn thiện API tra cứu lịch sử theo khoảng thời gian.
- Hỗ trợ lưu trữ dữ liệu khi khởi động lại hệ thống.

## Kế hoạch tuần 6

- Xây dựng Notification Service.
- Tích hợp SignalR.
- Phát sự kiện khi cảm biến vượt ngưỡng.
- Gửi thông báo cảnh báo realtime đến client.
## Tiến độ tuần 6

- Xây dựng NotificationService.
- Tích hợp SignalR.
- Xây dựng AlertHub.
- Tạo hàng đợi sensor-alerts trên RabbitMQ.
- MonitorWorker phát cảnh báo khi giá trị vượt ngưỡng.
- NotificationService tiếp nhận và gửi cảnh báo realtime.
- Xây dựng giao diện hiển thị cảnh báo trên trình duyệt.
- Kiểm thử thành công cảnh báo từ 3 cảm biến giả lập.

## Kế hoạch tuần 7

- Hoàn thiện giao diện Dashboard.
- Hiển thị danh sách cảm biến.
- Hiển thị giá trị đo mới nhất.
- Xây dựng biểu đồ dữ liệu.
- Hiển thị trạng thái cảm biến.
- Tra cứu lịch sử dữ liệu.