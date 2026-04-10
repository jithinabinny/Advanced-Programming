import socket

# Create Client Socket
client =socket.socket(socket.AF_INET, socket.SOCK_STREAM)

# Connect to Server
client.connect(("localhost", 5000))

print("Welcome to EasyDrive Registration")

# Collect Customer Details
name = input("Enter your name : ")
address = input("Enter your Address : ")
pps = input("Enter your PPS Number : ")
license_no = input("Enter your Driving License Number :")

# Sent Data to Server
data = name + "," + address + "," + pps + "," + license_no
client.send(data.encode())

# Receive Registration Number
reg_no = client.recv(1024).decode()

print("Registration Successful..........")
print("Your Registration Number is : ", reg_no)

client.close()