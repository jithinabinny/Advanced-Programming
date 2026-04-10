import requests
from bs4 import BeautifulSoup
import csv
import os

# Show Current Working Directory (for Debugging)
print("Current Folder :", os.getcwd())

# URL
url = "https://books.toscrape.com/catalogue/category/books/travel_2/index.html"

# Sent Request
page = requests.get(url)

# Parse HTML
soup = BeautifulSoup(page.text, "html.parser")

# Find all Books
book = soup.find_all("article", class_="product_pod")

# File Path
file_path = "C:/Users/hp/WebScraperPython/book.csv"

# Write Data to CSV File

with open(file_path, "w", newline="", encoding="utf-8") as file:
    writer = csv.writer(file)

    # Header
    writer.writerow(["Book Name", "Rating", "Price"])

    # Data
    for b in book:
        name = b.h3.a["title"]
        price = b.find("p", class_="price_color").text
        rating = b.find("p", class_="star-rating")["class"][1]

        writer.writerow([name, rating, price])

print("\n Data Saved Successfully in book.csv")

# Read Data from CSV

print("\n Data From CSV File: \n")

with open(file_path, "r", encoding="utf-8") as file:
    reader = csv.reader(file)

    for row in reader:
        print(row)