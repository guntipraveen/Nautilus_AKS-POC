# Nautilus Gateway

## Overview

Nautilus Gateway is a sample ASP.NET Core Razor Pages application demonstrating an Istio Canary Deployment on Kubernetes.

The application is intentionally simple and contains:

- ASP.NET Core (.NET 10)
- Razor Pages
- Docker support
- Kubernetes manifests
- Istio VirtualService
- Istio DestinationRule

The same Docker image is used for both Version 1 and Version 2.

Application behavior changes only through environment variables.

---

# Features

- Single Docker Image
- Kubernetes Deployments
- Istio Traffic Splitting
- Canary Deployment
- Zero Database
- Zero Authentication
- Environment Variable Based Versioning

---

# Technology Stack

- ASP.NET Core (.NET 10)
- Razor Pages
- Docker
- Kubernetes
- Istio Service Mesh

---

# Project Structure

```
Nautilus.Gateway.Web
│
├── Configuration
├── Pages
├── ViewModels
├── Dockerfile
├── appsettings.json
└── k8s
```

---

# Build

```
dotnet restore
dotnet build
```

Run locally

```
dotnet run
```

---

# Docker

Build

```
docker build -t Nautilus-gateway:latest .
```

Run Version 1

```
docker run -d --name gateway-v1 -p 8087:8080 ^
-e APPLICATION_VERSION=V1 ^
Nautilus-gateway:latest
```

Run Version 2

```
docker run -d --name gateway-v2 -p 8086:8080 ^
-e APPLICATION_VERSION=V2 ^
Nautilus-gateway:latest
```

---

# Kubernetes Deployment

Deploy

```
kubectl apply -f k8s/
```

Verify

```
kubectl get deployments
kubectl get pods
kubectl get svc
```

---

# Istio Deployment

Deploy

```
kubectl apply -f destinationrule.yaml
kubectl apply -f virtualservice.yaml
```

Verify

```
kubectl get destinationrule
kubectl get virtualservice
```

---

# Canary Deployment

100% Version 1

```
weight: 100
weight: 0
```

90 / 10

```
weight: 90
weight: 10
```

50 / 50

```
weight: 50
weight: 50
```

100% Version 2

```
weight: 0
weight: 100
```

Apply

```
kubectl apply -f virtualservice.yaml
```

---

# Validation

Open

```
http://localhost
```

Verify

- Application Name
- Version
- Environment
- Machine Name
- Request ID
- Current Time

During traffic shifting, the displayed Version should change according to the configured traffic weights.

---

# Cleanup

```
kubectl delete -f k8s/
```

---

# Future Enhancements

- Azure Kubernetes Service (AKS)
- Azure DevOps CI/CD
- GitHub Actions
- Helm Charts
- Prometheus
- Grafana
- Kiali
- Argo Rollouts