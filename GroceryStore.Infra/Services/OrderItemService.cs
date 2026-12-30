using System;

using FluentValidation;
using GalaxyTraining.Core.DTOs.OrderItem;
using GalaxyTraining.Core.Models;
using GalaxyTraining.Core.Repository;
using GalaxyTraining.Core.Services;
using System.Collections.Generic;
using System.Linq;

namespace GalaxyTraining.Infra.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository orderItemRepository;
        private readonly IOrderRepository orderRepository;

        private readonly IValidator<CreateOrderItemDto> createValidator;
        private readonly IValidator<UpdateOrderItemDto> updateValidator;

        public OrderItemService(
            IOrderItemRepository _orderItemRepository,
            IOrderRepository _orderRepository,
            IValidator<CreateOrderItemDto> _createValidator,
            IValidator<UpdateOrderItemDto> _updateValidator)
        {
            orderItemRepository = _orderItemRepository;
            orderRepository = _orderRepository;
            createValidator = _createValidator;
            updateValidator = _updateValidator;
        }

        // CHECK ORDER STATUS
        private void EnsureOrderIsEditable(int orderId)
        {
            var order = orderRepository.GetOrderById(orderId);

            if (order == null)
                throw new KeyNotFoundException("common.not_found");

            if (order.Status == "CANCELLED" ||
                order.Status == "DELIVERED")
            {
                throw new ValidationException(
                    "order.cannot_modify"
                );
            }
        }

        // GET ALL ITEMS BY ORDER ID
        public List<OrderItemResponseDto> GetByOrderId(int orderId)
        {
            if (orderId <= 0)
                throw new ValidationException("order.id.invalid");

            var items = orderItemRepository.GetOrderItems(orderId);

            return items.Select(x => new OrderItemResponseDto
            {
                OrderItemId = x.OrderItemId,
                OrderId = x.OrderId,
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                SubTotal = x.Quantity * x.UnitPrice
            }).ToList();
        }

        // GET ITEM BY ID
        public OrderItemResponseDto GetById(int orderItemId)
        {
            if (orderItemId <= 0)
                throw new ValidationException("order_item.id.invalid");

            var item = orderItemRepository.GetOrderItemById(orderItemId);

            if (item == null)
                throw new KeyNotFoundException("common.not_found");

            return new OrderItemResponseDto
            {
                OrderItemId = item.OrderItemId,
                OrderId = item.OrderId,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                SubTotal = item.Quantity * item.UnitPrice
            };
        }

        // CREATE ORDER ITEM
        public int Create(CreateOrderItemDto dto)
        {
            createValidator.ValidateAndThrow(dto);

            EnsureOrderIsEditable(dto.OrderId);

            return orderItemRepository.CreateOrderItem(
                dto.OrderId,
                dto.ProductId,
                dto.Quantity
            );
        }

        // UPDATE ORDER ITEM
        public int Update(UpdateOrderItemDto dto)
        {
            updateValidator.ValidateAndThrow(dto);

            var existingItem =
                orderItemRepository.GetOrderItemById(dto.OrderItemId);

            if (existingItem == null)
                throw new KeyNotFoundException("common.not_found");

            EnsureOrderIsEditable(existingItem.OrderId);

            return orderItemRepository.UpdateOrderItem(
                dto.OrderItemId,
                dto.Quantity
            );
        }

        // DELETE ORDER ITEM
        public int Delete(int orderItemId)
        {
            if (orderItemId <= 0)
                throw new ValidationException("order_item.id.invalid");

            var existingItem =
                orderItemRepository.GetOrderItemById(orderItemId);

            if (existingItem == null)
                throw new KeyNotFoundException("common.not_found");

            EnsureOrderIsEditable(existingItem.OrderId);

            return orderItemRepository.DeleteOrderItem(orderItemId);
        }
    }
}