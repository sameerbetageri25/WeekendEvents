# AWS Serverless Event Notifier

A production-ready serverless application built using AWS Lambda (.NET) that fetches live events from Ticketmaster and sends notifications via Email (AWS SES) and WhatsApp (Twilio).

---

## 🚀 Features
- Fetches live events using Ticketmaster Discovery API
- Sends email notifications using AWS Simple Email Service (SES)
- Sends WhatsApp notifications using Twilio API
- Fully serverless and scalable
- Secure configuration using environment variables
- Deployed and tested on AWS

---

## 🏗️ Architecture Overview

Ticketmaster API  
⬇  
AWS Lambda (.NET)  
⬇  
Email (AWS SES) & WhatsApp (Twilio)

---

## 🛠️ Tech Stack
- AWS Lambda (.NET 8)
- Amazon SES
- Twilio WhatsApp API
- Ticketmaster Discovery API
- C#
- AWS IAM
- Amazon CloudWatch

---

## 🔐 Configuration
This application uses environment variables for secure configuration:

- TICKETMASTER_API_KEY
- EMAIL_FROM
- EMAIL_TO
- AWS_REGION
- TWILIO_ACCOUNT_SID
- TWILIO_AUTH_TOKEN
- TWILIO_WHATSAPP_FROM
- TWILIO_WHATSAPP_TO

No secrets are hardcoded.

---

## 📬 Output
- Sends an email with a list of upcoming events
- Sends a WhatsApp message with event details

---

## 💡 Key Learnings
- Designing serverless architectures on AWS
- Integrating third-party APIs
- Secure secrets handling
- Multi-channel notification systems
- Debugging real-world cloud issues

---

## 🚧 Future Enhancements
- EventBridge scheduler (weekly automation)
- HTML email templates
- User preferences (city, category)
- Multiple event providers

---

## 📌 Author
Sameer Betageri  
