import socket
import sqlite3
import random

# Create Database 
conn = sqlite3.connect("Easydrive.db")
cursor = conn.cursor()

# Create Table 
cursor.execute("""
CREATE TABLE IF NOT EXISTS customers (
               reg_no TEXT,
               name TEXT,
               address TEXT,
               pps TEXT,
               license TEXT
)
""")
conn.commit()

# Start Server

server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind(("localhost", 5000))
server.listen(1)

print("Server Started..........")
print("Waiting for Client Connection.........")

while True:
    client, address = server.accept()
    print("Client Connected:", address)

    # Receive Data from Client
    data = client.recv(1024).decode()

    # Split the Received Data
    name, address, pps, license_no = data.split(",")

    #Generate Simple Registration Number
    reg_no = "ED" + str(random.randint(1000, 9999))

    # Store Data in Database
    cursor.execute("INSERT INTO customers VALUES (?, ?, ?, ?, ?)",
                   (reg_no, name, address, pps, license_no))
    conn.commit()

    # Send Registration Number Back to Client
    client.send(reg_no.encode())

    client.close()